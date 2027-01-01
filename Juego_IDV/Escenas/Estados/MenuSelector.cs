using Raylib_cs;

// Selección de nivel; el progreso pertenece al contexto de la sesión.
public class MenuSelector : IEstadoEscena
{
    private readonly int nivelMaximoDesbloqueado;

    public MenuSelector(int nivelMaximoDesbloqueado)
    {
        this.nivelMaximoDesbloqueado = nivelMaximoDesbloqueado;
    }

    public void ReadInput(ContextoEscena contexto)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.B))
        {
            contexto.CambiarEstado(new MenuInicial());
            return;
        }

        int elegido = 0;
        if (Raylib.IsKeyPressed(KeyboardKey.One)) elegido = 1;
        else if (Raylib.IsKeyPressed(KeyboardKey.Two)) elegido = 2;
        else if (Raylib.IsKeyPressed(KeyboardKey.Three)) elegido = 3;

        if (contexto.NivelDesbloqueado(elegido))
            contexto.CambiarEstado(new PantallaCarga(elegido));
    }

    public void FixedUpdate(ContextoEscena contexto, double fixedTimeStep) { }

    public void Render()
    {
        Raylib.DrawText("SELECCIÓN DE NIVEL", 100, 100, 80, Color.White);
        for (int i = 1; i <= ContextoEscena.TotalNiveles; i++)
        {
            bool desbloqueado = i <= nivelMaximoDesbloqueado;
            string texto = desbloqueado ? $"{i} - Nivel {i}" : $"{i} - Nivel {i} (bloqueado)";
            Raylib.DrawText(texto, 100, 300 + (i - 1) * 80, 40,
                desbloqueado ? Color.White : Color.Gray);
        }
        Raylib.DrawText("B - Volver", 100, 620, 40, Color.White);
    }
}
