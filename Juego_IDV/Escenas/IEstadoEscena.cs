// Contrato común de los estados que conforman la navegación del juego.
public interface IEstadoEscena
{
    // Procesa las entradas y permite solicitar un cambio de escena.
    void ReadInput(ContextoEscena contexto);

    // Actualiza la escena con un intervalo fijo en segundos y permite sus transiciones.
    void FixedUpdate(ContextoEscena contexto, double fixedTimeStep);

    // Dibuja la escena activa sin modificar la navegación.
    void Render();
}
