using Raylib_cs;

// Animación al recibir daño.
public class ADanio : IEstadoJugador
{
    public void Update(ContextoJugador contexto, Player jugador, float fixedTimeStep)
    {
        if (!jugador.GetAlive())
        {
            contexto.CambiarEstado(new ADerrota());
            return;
        }

        // Reutiliza el bloqueo por daño de Player, sin un segundo temporizador.
        if (jugador.PuedeControlarse())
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
            jugador.GetSize(), jugador.GetSize(), Color.Red);
    }
}
