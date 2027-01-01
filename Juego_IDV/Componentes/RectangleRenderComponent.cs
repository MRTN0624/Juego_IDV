using Raylib_cs;

// Componente reutilizable: obtiene la geometría, el color y la visibilidad
// actuales de su propietario. No guarda una copia de la posición.
public sealed class RectangleRenderComponent : IRenderComponent
{
    private readonly Func<Rectangle> obtenerRectangulo;
    private readonly Func<Color> obtenerColor;
    private readonly Func<bool>? esVisible;

    public RectangleRenderComponent(Func<Rectangle> obtenerRectangulo,
        Func<Color> obtenerColor, Func<bool>? esVisible = null)
    {
        this.obtenerRectangulo = obtenerRectangulo;
        this.obtenerColor = obtenerColor;
        this.esVisible = esVisible;
    }

    public void Render()
    {
        if (esVisible != null && !esVisible()) return;

        Rectangle rectangulo = obtenerRectangulo();
        Raylib.DrawRectangle((int)rectangulo.X, (int)rectangulo.Y,
            (int)rectangulo.Width, (int)rectangulo.Height, obtenerColor());
    }
}
