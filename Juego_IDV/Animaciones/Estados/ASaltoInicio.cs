using Raylib_cs;

// Primer tramo visual del salto.
public class ASaltoInicio : IEstadoJugador
{
    private float tiempo;
    private const float duracion = 0.10f;

    public void Update(ContextoJugador contexto, Player jugador, float fixedTimeStep)
    {
        if (!jugador.GetAlive())
        {
            contexto.CambiarEstado(new ADerrota());
            return;
        }

        if (jugador.EstaEnSuelo())
        {
            contexto.CambiarEstado(new ASaltoCaida());
            return;
        }

        tiempo += fixedTimeStep;

        if (tiempo >= duracion)
            contexto.CambiarEstado(new ASaltoAire());
    }

    public void Render(Player jugador)
    {
        Raylib.DrawRectangle((int)jugador.GetX(), (int)jugador.GetY(),
            jugador.GetSize(), jugador.GetSize(), Color.SkyBlue);
    }
}
