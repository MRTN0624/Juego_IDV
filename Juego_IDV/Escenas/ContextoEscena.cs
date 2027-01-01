// Contexto del patrón State: mantiene una referencia al estado activo.
public class ContextoEscena
{
    // El juego comienza en el menú inicial.
    private IEstadoEscena estado = new MenuInicial();

    // El progreso se carga una vez y se conserva entre sesiones.
    private readonly ProgresoNiveles progreso = new ProgresoNiveles();
    public const int TotalNiveles = ProgresoNiveles.TotalNiveles;
    public int NivelMaximoDesbloqueado => progreso.NivelMaximoDesbloqueado;

    public bool NivelDesbloqueado(int numeroNivel)
    {
        return progreso.NivelDesbloqueado(numeroNivel);
    }

    public void DesbloquearSiguienteNivel(int numeroNivel)
    {
        progreso.DesbloquearSiguienteNivel(numeroNivel);
    }

    public void GuardarProgreso()
    {
        progreso.GuardarSiSucio();
    }

    public bool ReiniciarProgreso()
    {
        progreso.ReiniciarProgreso();
        // La confirmación es un punto de guardado: el borrado debe persistir.
        return progreso.GuardarSiSucio();
    }

    // Indica al GameLoop que debe finalizar de forma ordenada.
    public bool SalidaSolicitada { get; private set; }

    public void SolicitarSalida()
    {
        SalidaSolicitada = true;
    }

    // Sustituye la referencia actual por el estado solicitado.
    public void CambiarEstado(IEstadoEscena nuevoEstado)
    {
        estado = nuevoEstado;
        // Punto de guardado: solo escribe si se desbloqueó un nivel nuevo.
        GuardarProgreso();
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
