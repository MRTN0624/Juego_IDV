using Raylib_cs;

public class MenuCreditos : IEstadoEscena
{
    public void ReadInput(ContextoEscena contexto)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.B))
        {
            contexto.CambiarEstado(new MenuInicial());
        }
    }

    public void FixedUpdate(ContextoEscena contexto, double fixedTimeStep)
    {
    }

    public void Render()
    {
        Raylib.DrawText("CREDITOS", 100, 100, 80, Color.White);

        Raylib.DrawText("Martín Carmona Espartero", 100, 300, 40, Color.White);

        Raylib.DrawText("Sofía Marlene García Barbarán", 100, 380, 40, Color.White);

        Raylib.DrawText("Daniel Jiménez Gómez", 100, 460, 40, Color.White);

        Raylib.DrawText("Adriel Nava de Santos", 100, 540, 40, Color.White);

        Raylib.DrawText("B - Volver", 100, 700, 40, Color.White);
    }
}