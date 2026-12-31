using Raylib_cs;
using System.Numerics;

public class Enemy: Character
{


    // Constructor -> Inicializa el personaje
    public Enemy(float x, float y): base(x,y,200.0f, 0.0f, 50, true, 50)
    {
        
    }


    public virtual void Update(float fixedTimeStep, List<Tile> groundTiles, List<Tile> wallTiles, Player player)
    {
        
    }

    protected void commonUpdate(float fixedTimeStep, List<Tile> groundTiles, List<Tile> wallTiles, Player player)
    {
        base.Update();

        isGrounded = true;

        foreach (Tile tile in groundTiles)
        {
            if (collisionWithTiles(tile))
            {
                isGrounded = true;
            }
        }

        foreach (Tile tile in wallTiles)
        {
            if (collisionWithTiles(tile))
            {
                horizontalSpeed = -horizontalSpeed;
            }
        }

        if (collisionWithPlayer(player))
        {
            if (posX > player.GetX()) player.RecibirDanho(-1, 5);
            else player.RecibirDanho(1, 5);
        }
    }

    // Render() -> Dibuja al jugador
    public void Render()
    {
        // Dibuja al personaje como un cuadrado azul
        Raylib.DrawRectangle(
            (int)posX,
            (int)posY,
            characterSize,
            characterSize,
            Color.DarkBlue
        );
    }

    public bool collisionWithPlayer(Player jugador)
    {
            bool horizontalCollision =
                jugador.GetX() + jugador.GetSize() > posX &&
                jugador.GetX() < posX + characterSize;

            bool verticalCollision =
                jugador.GetY() + jugador.GetSize() > posY &&
                jugador.GetY() < posY + characterSize;

            return horizontalCollision && verticalCollision;
    }

    public bool collisionWithTiles(Tile tile)
    {
        bool horizontalCollision =
            tile.GetX() + tile.GetSize() > posX &&
            tile.GetX() < posX + characterSize;

        bool verticalCollision =
            tile.GetY() + tile.GetSize() > posY &&
            tile.GetY() < posY + characterSize;

        return horizontalCollision && verticalCollision;
    }
}