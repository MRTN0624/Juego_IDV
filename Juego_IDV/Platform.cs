using Raylib_cs;

// Plataforma estática que el jugador utiliza como superficie de apoyo.
public class Platform : GameObject
{
    private float x;
    private float y;

    private float width;

    private float height;

    // Inicializa la posición y las dimensiones de la plataforma.
    public Platform(float x, float y, float width, float height)
    {
        this.x = x;
        this.y = y;
        this.width = width;
        this.height = height;
        EstablecerRenderComponent(new RectangleRenderComponent(
            () => new Rectangle(this.x, this.y, this.width, this.height),
            () => Color.Green));
    }

    // Devuelve la posición horizontal de la plataforma
    public float GetX()
    {
        return x;
    }

    // Devuelve la posición vertical de la plataforma
    public float GetY()
    {
        return y;
    }

    // Devuelve la anchura de la plataforma
    public float GetWidth()
    {
        return width;
    }

    // Devuelve la altura de la plataforma
    public float GetHeight()
    {
        return height;
    }
}
