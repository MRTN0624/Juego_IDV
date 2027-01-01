using Raylib_cs;

// Estado final de victoria. Se reinicia al comenzar otra partida.
public class AVictoria : IEstadoJugador
{
    public void Update(ContextoJugador contexto, Player jugador, float fixedTimeStep)
    {
        // El estado permanece activo hasta reiniciar el contexto.
    }

    public void Render(Player jugador)
    {
        Raylib.DrawRectangle((int)jugador.GetX(), (int)jugador.GetY(),
            jugador.GetSize(), jugador.GetSize(), Color.Gold);
    }
}
