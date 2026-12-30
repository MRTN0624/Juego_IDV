public class ContextoEscena
{
    private IEstadoEscena estado = new MenuInicial();

    public void CambiarEstado(IEstadoEscena nuevoEstado)
    {
        estado = nuevoEstado;
    }

    public void ReadInput()
    {
        estado.ReadInput(this);
    }

    public void FixedUpdate(double fixedTimeStep)
    {
        estado.FixedUpdate(this, fixedTimeStep);
    }

    public void Render()
    {
        estado.Render();
    }
}