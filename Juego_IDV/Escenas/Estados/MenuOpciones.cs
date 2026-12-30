using Raylib_cs;

// Escena de configuración del videojuego.
public class MenuOpciones : IEstadoEscena
{
    // Permite regresar o alternar el modo de pantalla sin cambiar de escena.
    public void ReadInput(ContextoEscena contexto)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.B))
        {
            contexto.CambiarEstado(new MenuInicial());
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.F))
        {
            Raylib.ToggleFullscreen();
        }
    }

    // Este estado no ejecuta la simulación de la partida.
    public void FixedUpdate(ContextoEscena contexto, double fixedTimeStep)
    {
    }

    // Dibuja las opciones de configuración disponibles.
    public void Render()
    {
        Raylib.DrawText("OPCIONES", 100, 100, 80, Color.White);

        Raylib.DrawText("F - Cambiar modo de pantalla", 100, 300, 40, Color.White);

        Raylib.DrawText("B - Volver", 100, 460, 40, Color.White);
    }
}
