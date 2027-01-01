// Contexto del patrón State: mantiene el estado de animación activo del jugador.
public class ContextoJugador
{
    // El jugador comienza en el estado de reposo.
    private IEstadoJugador estado = new AIdle();

    // Sustituye el estado de animación actual.
    public void CambiarEstado(IEstadoJugador nuevoEstado)
    {
        estado = nuevoEstado;
    }

    // Delega la actualización de la animación en el estado activo.
    public void Update(Player jugador, float fixedTimeStep)
    {
        estado.Update(this, jugador, fixedTimeStep);
    }

    // Delega el dibujo de la animación en el estado activo.
    public void Render(Player jugador)
    {
        estado.Render(jugador);
    }
}
