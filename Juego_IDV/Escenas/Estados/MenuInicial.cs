using Raylib_cs;

// Menú principal y punto de entrada a la navegación.
public class MenuInicial : IEstadoEscena
{
    // Procesa las opciones del menú. Solo se permite una transición por lectura.
    public void ReadInput(ContextoEscena contexto)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.C))
        {
            contexto.CambiarEstado(new MenuCreditos());
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.H))
        {
            contexto.CambiarEstado(new MenuAyuda());
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.O))
        {
            contexto.CambiarEstado(new MenuOpciones());
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.J))
        {
            contexto.CambiarEstado(new MenuSelector());
        }
    }

    // Este estado no ejecuta la simulación de la partida.
    public void FixedUpdate(ContextoEscena contexto, double fixedTimeStep)
    {
    }

    // Dibuja el título y las opciones de navegación.
    public void Render()
    {
        Raylib.DrawText("MENÚ INICIAL", 100, 100, 80, Color.White);

        Raylib.DrawText("J - Jugar", 100, 300, 40, Color.White);

        Raylib.DrawText("C - Créditos", 100, 380, 40, Color.White);

        Raylib.DrawText("H - Ayuda", 100, 460, 40, Color.White);

        Raylib.DrawText("O - Opciones", 100, 540, 40, Color.White);
    }
}
