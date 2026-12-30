using Raylib_cs;

// Escena que presenta a los integrantes del equipo.
public class MenuCreditos : IEstadoEscena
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

    // Dibuja los nombres del equipo y la opción de regresar.
    public void Render()
    {
        Raylib.DrawText("CRÉDITOS", 100, 100, 80, Color.White);

        Raylib.DrawText("Martín Carmona Espartero", 100, 300, 40, Color.White);

        Raylib.DrawText("Sofía Marlene García Barbarán", 100, 380, 40, Color.White);

        Raylib.DrawText("Daniel Jiménez Gómez", 100, 460, 40, Color.White);

        Raylib.DrawText("Adriel Nava de Santos", 100, 540, 40, Color.White);

        Raylib.DrawText("B - Volver", 100, 700, 40, Color.White);
    }
}
