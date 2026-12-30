public interface IEstadoEscena
{
    void ReadInput(ContextoEscena contexto);

    void FixedUpdate(ContextoEscena contexto, double fixedTimeStep);

    void Render();
}