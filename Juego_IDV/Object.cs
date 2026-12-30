using Raylib_cs;

public class Object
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
    // Render() -> Dibuja al jugador
    public void Render()
    {
        if (visible)
        {
            switch (powerType)
            {
                case 0:
                    Raylib.DrawRectangle(
                        (int)objectX,
                        (int)objectY,
                        ObjectSize,
                        ObjectSize,
                        Color.Yellow
                        );
                    break;
                case 1:
                    Raylib.DrawRectangle(
                        (int)objectX,
                        (int)objectY,
                        ObjectSize,
                        ObjectSize,
                        Color.Red
                        );
                    break;
                case 2:
                    Raylib.DrawRectangle(
                        (int)objectX,
                        (int)objectY,
                        ObjectSize,
                        ObjectSize,
                        Color.Purple
                        );
                    break;
                case 3:
                    Raylib.DrawRectangle(
                        (int)objectX,
                        (int)objectY,
                        ObjectSize,
                        ObjectSize,
                        Color.Orange
                        );
                    break;
            }
        }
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