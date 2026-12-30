using Raylib_cs;

// Detiene la simulación sin destruir la instancia de la partida.
public class MenuPausa : IEstadoEscena
{
    // Conserva la partida original para reanudarla sin reiniciar.
    private EscenaNivel escenaNivel;

    // Recibe la instancia activa al entrar en pausa.
    public MenuPausa(EscenaNivel escenaNivel)
    {
        this.escenaNivel = escenaNivel;
    }

    // Permite reanudar la misma partida o regresar al menú inicial.
    public void ReadInput(ContextoEscena contexto)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.Escape) ||
            Raylib.IsKeyPressed(KeyboardKey.C))
        {
            // Reutiliza el mismo objeto para conservar la posición y la cámara.
            contexto.CambiarEstado(escenaNivel);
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

    // Dibuja las opciones de pausa en coordenadas de pantalla.
    public void Render()
    {
        Raylib.DrawText("PAUSA", 100, 100, 80, Color.White);

        Raylib.DrawText("C - Continuar", 100, 300, 40, Color.White);

        Raylib.DrawText("ESC - Continuar", 100, 380, 40, Color.White);

        Raylib.DrawText("B - Volver al menú inicial", 100, 460, 40, Color.White);
    }
}
