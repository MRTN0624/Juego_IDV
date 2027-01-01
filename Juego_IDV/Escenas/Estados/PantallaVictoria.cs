using Raylib_cs;

// Escena que se activa al alcanzar la puerta de salida.
public class PantallaVictoria : IEstadoEscena
{
    private readonly int numeroNivel;

    public PantallaVictoria(int numeroNivel)
    {
        this.numeroNivel = numeroNivel;
    }

    // Permite avanzar al siguiente nivel, repetir el actual o regresar al menú.
    public void ReadInput(ContextoEscena contexto)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.C) &&
            numeroNivel < ContextoEscena.TotalNiveles &&
            contexto.NivelDesbloqueado(numeroNivel + 1))
        {
            contexto.CambiarEstado(new PantallaCarga(numeroNivel + 1));
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.R))
        {
            // Una nueva escena reinicia el nivel y el estado del Singleton Player.
            contexto.CambiarEstado(new EscenaNivel(numeroNivel));
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.B))
        {
            contexto.CambiarEstado(new MenuInicial());
        }
    }

    // Este estado no ejecuta la simulación de la partida.
    public void FixedUpdate(ContextoEscena contexto, double fixedTimeStep)
    {
    }

    // Dibuja el mensaje de victoria y las opciones disponibles.
    public void Render()
    {
        Raylib.DrawText("¡VICTORIA!", 100, 100, 80, Color.Green);

        Raylib.DrawText($"¡Has completado el nivel {numeroNivel}!", 100, 300, 40, Color.White);

        Raylib.DrawText("R - Volver a jugar", 100, 460, 40, Color.White);
        Raylib.DrawText("B - Volver al menú inicial", 100, 540, 40, Color.White);

        if (numeroNivel < ContextoEscena.TotalNiveles)
            Raylib.DrawText($"C - Continuar al nivel {numeroNivel + 1}", 100, 380, 40, Color.White);
        else
            Raylib.DrawText("¡Has completado los tres niveles!", 100, 660, 36, Color.Green);
    }
}
