using System.Text.Json;

// Dirty Flag: el progreso vive en memoria y solo se escribe si ha cambiado.
public sealed class ProgresoNiveles
{
    public const int TotalNiveles = 3;
    private readonly string rutaGuardado;

    public int NivelMaximoDesbloqueado { get; private set; } = 1;
    public bool Sucio { get; private set; }

    public ProgresoNiveles() : this(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Juego_IDV", "progreso.json"))
    {
    }

    // Una ruta explícita permite probar el guardado sin tocar el progreso real.
    public ProgresoNiveles(string rutaGuardado)
    {
        this.rutaGuardado = Path.GetFullPath(rutaGuardado);
        Cargar();
    }

    public bool NivelDesbloqueado(int numeroNivel)
    {
        return numeroNivel >= 1 && numeroNivel <= NivelMaximoDesbloqueado;
    }

    public void DesbloquearSiguienteNivel(int numeroNivel)
    {
        if (!NivelDesbloqueado(numeroNivel) || numeroNivel >= TotalNiveles)
            return;

        int siguienteNivel = numeroNivel + 1;
        if (siguienteNivel <= NivelMaximoDesbloqueado)
            return;

        NivelMaximoDesbloqueado = siguienteNivel;
        Sucio = true;
    }

    // Elimina el desbloqueo de niveles 2 y 3; conserva el nivel inicial.
    public void ReiniciarProgreso()
    {
        if (NivelMaximoDesbloqueado == 1) return;
        NivelMaximoDesbloqueado = 1;
        Sucio = true;
    }

    private void Cargar()
    {
        try
        {
            if (!File.Exists(rutaGuardado)) return;

            using JsonDocument datos = JsonDocument.Parse(File.ReadAllText(rutaGuardado));
            if (datos.RootElement.ValueKind == JsonValueKind.Object &&
                datos.RootElement.TryGetProperty(nameof(NivelMaximoDesbloqueado), out JsonElement valor) &&
                valor.ValueKind == JsonValueKind.Number &&
                valor.TryGetInt32(out int nivel) && nivel >= 1 && nivel <= TotalNiveles)
            {
                NivelMaximoDesbloqueado = nivel;
            }
            else
            {
                Console.Error.WriteLine("Progreso no válido; se comienza desde el nivel 1.");
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            Console.Error.WriteLine($"No se pudo cargar el progreso: {ex.Message}");
        }
        // Cargar no modifica los datos persistidos, por lo que la bandera sigue limpia.
        Sucio = false;
    }

    public bool GuardarSiSucio()
    {
        if (!Sucio)
            return true; // No crea el archivo ni escribe en disco.

        try
        {
            string carpeta = Path.GetDirectoryName(rutaGuardado)!;
            Directory.CreateDirectory(carpeta);
            string temporal = rutaGuardado + ".tmp";
            string json = JsonSerializer.Serialize(new { NivelMaximoDesbloqueado });
            // Sustituye el archivo anterior solo una vez escrita la versión nueva.
            File.WriteAllText(temporal, json);
            File.Move(temporal, rutaGuardado, overwrite: true);
            Sucio = false;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Si falla, la bandera sigue activa para intentar guardar al salir.
            Console.Error.WriteLine($"No se pudo guardar el progreso: {ex.Message}");
            return false;
        }
    }
}
