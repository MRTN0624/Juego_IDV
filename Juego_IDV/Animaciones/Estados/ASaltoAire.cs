using Raylib_cs;

// Animación durante el vuelo del jugador.
public class ASaltoAire : IEstadoJugador
{
    public void Update(ContextoJugador contexto, Player jugador, float fixedTimeStep)
    {
        if (!jugador.GetAlive())
        {
            contexto.CambiarEstado(new ADerrota());
            return;
        }

        // Solo una colisión real con el suelo o una plataforma termina el vuelo.
        if (jugador.EstaEnSuelo())
            contexto.CambiarEstado(new ASaltoCaida());
    }

    public void Render(Player jugador)
    {
        Raylib.DrawRectangle((int)jugador.GetX(), (int)jugador.GetY(),
            jugador.GetSize(), jugador.GetSize(), Color.Purple);
    }
}
