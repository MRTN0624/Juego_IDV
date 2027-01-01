using Raylib_cs;

// Estado final de derrota. Se reinicia al comenzar otra partida.
public class ADerrota : IEstadoJugador
{
    public void Update(ContextoJugador contexto, Player jugador, float fixedTimeStep)
    {
        // El estado permanece activo hasta reiniciar el contexto.
    }

    public void Render(Player jugador)
    {
        Raylib.DrawRectangle((int)jugador.GetX(), (int)jugador.GetY(),
            jugador.GetSize(), jugador.GetSize(), Color.Maroon);
    }
}
