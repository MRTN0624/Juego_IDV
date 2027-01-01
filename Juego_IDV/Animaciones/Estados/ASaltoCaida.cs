using Raylib_cs;

// Animación breve al aterrizar.
public class ASaltoCaida : IEstadoJugador
{
    private float tiempo;
    private const float duracion = 0.12f;

    public void Update(ContextoJugador contexto, Player jugador, float fixedTimeStep)
    {
        if (!jugador.GetAlive())
        {
            contexto.CambiarEstado(new ADerrota());
            return;
        }

        if (!jugador.EstaEnSuelo() && jugador.GetSpeedY() < 0)
        {
            contexto.CambiarEstado(new ASaltoInicio());
            return;
        }

        if (!jugador.EstaEnSuelo())
        {
            contexto.CambiarEstado(new ASaltoAire());
            return;
        }

        tiempo += fixedTimeStep;

        if (tiempo >= duracion)
        {
            if (jugador.GetDirection() != 0)
                contexto.CambiarEstado(new AMovimientoLateral());
            else
                contexto.CambiarEstado(new AIdle());
        }
    }

    public void Render(Player jugador)
    {
        Raylib.DrawRectangle((int)jugador.GetX(), (int)jugador.GetY(),
            jugador.GetSize(), jugador.GetSize(), Color.Violet);
    }
}
