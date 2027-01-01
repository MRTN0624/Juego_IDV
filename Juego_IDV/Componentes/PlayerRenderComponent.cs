// El componente visual del jugador utiliza el State ya existente.
// No decide ni modifica el estado de animación.
public sealed class PlayerRenderComponent : IRenderComponent
{
    private readonly Player jugador;
    private readonly ContextoJugador contextoJugador;

    public PlayerRenderComponent(Player jugador, ContextoJugador contextoJugador)
    {
        this.jugador = jugador;
        this.contextoJugador = contextoJugador;
    }

    public void Render()
    {
        contextoJugador.Render(jugador);
    }
}
