using Raylib_cs;

// Escena de derrota preparada para conectarse al futuro sistema de vida.
// La transición desde EscenaNivel se incorporará cuando exista dicha mecánica.
public class PantallaGameOver : IEstadoEscena
{
    // Permite empezar una partida nueva o regresar al menú inicial.
    public void ReadInput(ContextoEscena contexto)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.R))
        {
            // Una nueva instancia reinicia el nivel desde el principio.
            contexto.CambiarEstado(new EscenaNivel());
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

    // Dibuja el resultado de derrota y las opciones disponibles.
    public void Render()
    {
        Raylib.DrawText("FIN DE LA PARTIDA", 100, 100, 80, Color.Red);

        Raylib.DrawText("R - Reiniciar nivel", 100, 300, 40, Color.White);

        Raylib.DrawText("B - Volver al menú inicial", 100, 380, 40, Color.White);
    }
}
