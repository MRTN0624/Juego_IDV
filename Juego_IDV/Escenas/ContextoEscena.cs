// Contexto del patrón State: mantiene una referencia al estado activo.
public class ContextoEscena
{
    // El juego comienza en el menú inicial.
    private IEstadoEscena estado = new MenuInicial();

    // Sustituye la referencia actual por el estado solicitado.
    public void CambiarEstado(IEstadoEscena nuevoEstado)
    {
        estado = nuevoEstado;
    }

    // Delega la lectura de entradas y pasa su propia referencia.
    public void ReadInput()
    {
        estado.ReadInput(this);
    }

    // Delega la actualización fija en el estado que esté activo.
    public void FixedUpdate(double fixedTimeStep)
    {
        estado.FixedUpdate(this, fixedTimeStep);
    }

    // Delega el dibujo en el estado activo mediante polimorfismo.
    public void Render()
    {
        estado.Render();
    }
}
