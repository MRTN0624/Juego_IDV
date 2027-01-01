using Raylib_cs;

// Escena de configuración del videojuego.
public class MenuOpciones : IEstadoEscena
{
    private bool confirmarReinicio;
    private string mensajeProgreso = "";
    private bool errorGuardado;

    public void ReadInput(ContextoEscena contexto)
    {
        if (confirmarReinicio)
        {
            if (Raylib.IsKeyPressed(KeyboardKey.S))
            {
                bool guardado = contexto.ReiniciarProgreso();
                errorGuardado = !guardado;
                mensajeProgreso = guardado
                    ? "Progreso eliminado. Nivel 1 disponible."
                    : "No se pudo guardar. Pulsa R para reintentar.";
                confirmarReinicio = false;
            }
            else if (Raylib.IsKeyPressed(KeyboardKey.N) ||
                     Raylib.IsKeyPressed(KeyboardKey.Escape) ||
                     Raylib.IsKeyPressed(KeyboardKey.B))
            {
                confirmarReinicio = false;
            }
            return;
        }

        if (Raylib.IsKeyPressed(KeyboardKey.B))
        {
            contexto.CambiarEstado(new MenuInicial());
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.F))
        {
            Raylib.ToggleFullscreen();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.R))
        {
            confirmarReinicio = true;
            mensajeProgreso = "";
        }
    }

    public void FixedUpdate(ContextoEscena contexto, double fixedTimeStep) { }

    public void Render()
    {
        Raylib.DrawText("OPCIONES", 100, 100, 80, Color.White);
        Raylib.DrawText("F - Cambiar modo de pantalla", 100, 300, 40, Color.White);
        Raylib.DrawText("R - Eliminar progreso", 100, 380, 40, Color.White);
        Raylib.DrawText("B - Volver", 100, 460, 40, Color.White);

        if (confirmarReinicio)
        {
            Raylib.DrawText("¿Eliminar el progreso de los niveles?", 100, 620, 36, Color.White);
            Raylib.DrawText("Los niveles 2 y 3 volveran a bloquearse.", 100, 690, 34, Color.White);
            Raylib.DrawText("S - Confirmar", 100, 780, 40, Color.Red);
            Raylib.DrawText("N - Cancelar", 100, 860, 40, Color.White);
        }
        else if (mensajeProgreso.Length > 0)
        {
            Raylib.DrawText(mensajeProgreso, 100, 620, 34,
                errorGuardado ? Color.Red : Color.Green);
        }
    }
}
