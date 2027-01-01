using Raylib_cs;

public class Object : GameObject
{
    // Posición horizontal del jugador
    private float objectX;

    // Posición vertical del jugador
    private float objectY;

    // Tamaño del personaje
    public const int ObjectSize = 50;

    // Altura del suelo en coordenadas de pantalla
    public const float GroundY = 3720.0f;

    private Player player;

    private bool visible;

    private int powerType;
    
    // Constructor -> Inicializa el objeto
    public Object(float x, float y, Player jugador, int tipoPoder)
    {
        objectX = x;
        objectY = y;
        player = jugador;
        visible = true;
        powerType = tipoPoder;  // 0 corazón, 1 espada, 2 boomerang, 3 pistola
        EstablecerRenderComponent(new RectangleRenderComponent(
            () => new Rectangle(objectX, objectY, ObjectSize, ObjectSize),
            ObtenerColor,
            () => visible && powerType >= 0 && powerType <= 3));
    }

    // Update() -> Actualiza el movimiento del personaje
    public void Update(float fixedTimeStep)
    {
        if (CheckCollision(player) && visible)
        {
            visible = false;
            player.obteinArm(powerType);
        }
    }
    // Cada poder conserva su color original; el componente realiza el dibujo.
    private Color ObtenerColor()
    {
        return powerType switch
        {
            0 => Color.Yellow,
            1 => Color.Red,
            2 => Color.Purple,
            3 => Color.Orange,
            _ => Color.White
        };
    }

    public bool CheckCollision(Player player)
    {
        bool horizontalCollision =
            player.GetX() + player.GetSize() > objectX &&
            player.GetX() < objectX + ObjectSize;

        bool verticalCollision =
            player.GetY() + player.GetSize() > objectY &&
            player.GetY() < objectY + ObjectSize;

        return horizontalCollision && verticalCollision;
    }

    public float GetX()
    {
        return objectX;
    }

    public float GetY()
    {
        return objectY;
    }

    public bool GetVisible()
    {
        return visible;
    }
}