using Raylib_cs;

// Escena que se activa al alcanzar la puerta de salida.
public class PantallaVictoria : IEstadoEscena
{
    // Permite regresar al menú inicial después de ganar.
    public void ReadInput(ContextoEscena contexto)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.B))
        {
            contexto.CambiarEstado(new MenuInicial());
        }
    }

    // Este estado no ejecuta la simulación de la partida.
    public void FixedUpdate(ContextoEscena contexto, double fixedTimeStep)
    {
    }

    // Dibuja el mensaje de victoria y la opción de regresar.
    public void Render()
    {
        Raylib.DrawText("¡VICTORIA!", 100, 100, 80, Color.Green);

        Raylib.DrawText("¡Has completado el nivel!", 100, 300, 40, Color.White);

        Raylib.DrawText("B - Volver al menú inicial", 100, 460, 40, Color.White);
    }
}
