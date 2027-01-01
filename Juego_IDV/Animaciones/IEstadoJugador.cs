// Contrato común de los estados de animación del jugador.
public interface IEstadoJugador
{
    void Update(ContextoJugador contexto, Player jugador, float fixedTimeStep);
    void Render(Player jugador);
}
