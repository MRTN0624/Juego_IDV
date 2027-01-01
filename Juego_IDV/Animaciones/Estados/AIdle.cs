using Raylib_cs;

// Animación de reposo.
public class AIdle : IEstadoJugador
{
    public void Update(ContextoJugador contexto, Player jugador, float fixedTimeStep)
    {
        if (!jugador.GetAlive())
        {
            contexto.CambiarEstado(new ADerrota());
            return;
        }

        if (!jugador.EstaEnSuelo() && jugador.GetSpeedY() < 0)
            contexto.CambiarEstado(new ASaltoInicio());
        else if (!jugador.EstaEnSuelo())
            contexto.CambiarEstado(new ASaltoAire());
        else if (jugador.GetDirection() != 0)
            contexto.CambiarEstado(new AMovimientoLateral());
    }

    public void Render(Player jugador)
    {
        Raylib.DrawRectangle((int)jugador.GetX(), (int)jugador.GetY(),
            jugador.GetSize(), jugador.GetSize(), Color.Blue);
    }
}
