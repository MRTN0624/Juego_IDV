using Raylib_cs;

// Animación del lanzamiento de boomerang.
public class AAtaqueBoomerang : IEstadoJugador
{
    private float tiempo;
    private const float duracion = 0.30f;

    public void Update(ContextoJugador contexto, Player jugador, float fixedTimeStep)
    {
        if (!jugador.GetAlive())
        {
            contexto.CambiarEstado(new ADerrota());
            return;
        }

        tiempo += fixedTimeStep;

        if (tiempo >= duracion)
        {
            if (!jugador.EstaEnSuelo())
                contexto.CambiarEstado(new ASaltoAire());
            else if (jugador.GetDirection() != 0)
                contexto.CambiarEstado(new AMovimientoLateral());
            else
                contexto.CambiarEstado(new AIdle());
        }
    }

    public void Render(Player jugador)
    {
        Raylib.DrawRectangle((int)jugador.GetX(), (int)jugador.GetY(),
            jugador.GetSize(), jugador.GetSize(), Color.Green);
    }
}
