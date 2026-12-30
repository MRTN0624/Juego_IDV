using Raylib_cs;

// Escena de selección del nivel que se va a jugar.
public class MenuSelector : IEstadoEscena
{
    // Permite regresar o iniciar la carga del único nivel disponible.
    public void ReadInput(ContextoEscena contexto)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.B))
        {
            contexto.CambiarEstado(new MenuInicial());
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.One))
        {
            contexto.CambiarEstado(new PantallaCarga());
        }
    }

    // Este estado no ejecuta la simulación de la partida.
    public void FixedUpdate(ContextoEscena contexto, double fixedTimeStep)
    {
    }

    // Dibuja los niveles disponibles y la opción de regresar.
    public void Render()
    {
        Raylib.DrawText("SELECCIÓN DE NIVEL", 100, 100, 80, Color.White);

        Raylib.DrawText("1 - Nivel 1", 100, 300, 40, Color.White);

        Raylib.DrawText("B - Volver", 100, 460, 40, Color.White);
    }
}
