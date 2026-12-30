using Raylib_cs;

// Escena informativa con los controles y el objetivo de la partida.
public class MenuAyuda : IEstadoEscena
{
    // Regresa al menú inicial cuando se pulsa B.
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

    // Dibuja los controles reales del jugador y el objetivo.
    public void Render()
    {
        Raylib.DrawText("AYUDA", 100, 100, 80, Color.White);

        Raylib.DrawText("CONTROLES", 100, 300, 50, Color.White);

        Raylib.DrawText("A/D o izquierda/derecha - Mover", 100, 400, 40, Color.White);

        Raylib.DrawText("Espacio - Saltar", 100, 480, 40, Color.White);

        Raylib.DrawText("ESC - Pausa", 100, 560, 40, Color.White);

        Raylib.DrawText("OBJETIVO", 100, 760, 50, Color.White);

        Raylib.DrawText("Alcanza la puerta de salida", 100, 860, 40, Color.White);

        Raylib.DrawText("B - Volver", 100, 1060, 40, Color.White);
    }
}
