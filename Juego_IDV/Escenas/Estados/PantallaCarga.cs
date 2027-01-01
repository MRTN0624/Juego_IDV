using Raylib_cs;

// Estado intermedio que simula la preparación del nivel.
public class PantallaCarga : IEstadoEscena
{
    private readonly int numeroNivel;

    public PantallaCarga(int numeroNivel)
    {
        this.numeroNivel = numeroNivel;
    }

    // Tiempo de simulación acumulado, expresado en segundos.
    private double tiempoTranscurrido = 0.0;

    // Duración provisional; no representa una carga real de recursos.
    private const double TiempoCarga = 2.0;

    // No necesita leer entradas durante la espera.
    public void ReadInput(ContextoEscena contexto)
    {
    }

    // Acumula el paso fijo hasta completar la espera simulada.
    public void FixedUpdate(ContextoEscena contexto, double fixedTimeStep)
    {
        tiempoTranscurrido += fixedTimeStep;

        if (tiempoTranscurrido >= TiempoCarga)
        {
            // Crea la partida cuando finaliza la espera.
            contexto.CambiarEstado(new EscenaNivel(numeroNivel));
        }
    }

    // Dibuja el mensaje de carga mientras el Game Loop sigue ejecutándose.
    public void Render()
    {
        Raylib.DrawText("CARGANDO...", 100, 100, 80, Color.White);

        Raylib.DrawText($"Preparando el nivel {numeroNivel}", 100, 300, 40, Color.White);
    }
}
