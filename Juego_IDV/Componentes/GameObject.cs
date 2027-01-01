// Un objeto del juego compone su representación visual, no la implementa.
public abstract class GameObject
{
    private IRenderComponent? renderComponent;

    protected void EstablecerRenderComponent(IRenderComponent componente)
    {
        renderComponent = componente;
    }

    public void Render()
    {
        renderComponent?.Render();
    }
}
