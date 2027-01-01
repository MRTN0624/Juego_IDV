using System.Runtime.CompilerServices;
using Raylib_cs;

// Puerta que permite detectar la finalización del nivel.
public class ExitDoor : GameObject
{
    private float x;
    private float y;
    private float width;
    private float height;

    // Inicializa la posición y las dimensiones de la salida.
    public ExitDoor(float x, float y, float width, float height)
    {
        this.x = x;
        this.y = y;
        this.width = width;
        this.height = height;
        EstablecerRenderComponent(new RectangleRenderComponent(
            () => new Rectangle(this.x, this.y, this.width, this.height),
            () => Color.Yellow));
    }

    // Comprueba si el jugador está tocando la puerta de salida
    public bool CheckCollision(Player player)
    {
        // Comprueba el solapamiento de los rectángulos en ambos ejes.
        bool horizontalCollision =
            player.GetX() + player.GetSize() > x &&
            player.GetX() < x + width;

        bool verticalCollision =
            player.GetY() + player.GetSize() > y &&
            player.GetY() < y + height;

        return horizontalCollision && verticalCollision;
    }
}
