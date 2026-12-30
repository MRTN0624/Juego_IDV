using Raylib_cs;

public class MenuInicial : IEstadoEscena
{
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
    }

    public void FixedUpdate(ContextoEscena contexto, double fixedTimeStep)
    {
    }

    public void Render()
    {
        Raylib.DrawText("MENU INICIAL", 100, 100, 80, Color.White);

        Raylib.DrawText("C - Creditos", 100, 300, 40, Color.White);

        Raylib.DrawText("H - Ayuda", 100, 380, 40, Color.White);
    }
}