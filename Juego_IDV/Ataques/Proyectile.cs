using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public class Proyectile: Attack
{
    // Constructor -> Inicializa el proyectil
    public Proyectile(float x, float y, float sX, float sY, int size): base(x, y, sX, sY, size)
    {

    }

    public void Update(float fixedTimeStep, Character[] personajes)
    {
        posX += speedX * fixedTimeStep;
        posY += speedY * fixedTimeStep;
        foreach (Character c in personajes)
        {
            if (collisionWithCharacter(c))
            {
                c.lossLife(10);
            }
                
        }
    }
    // Render() -> Dibuja al jugador
    public void Render()
    {
        Raylib.DrawRectangle(
            (int)posX,
            (int)posY,
            attackSize,
            attackSize,
            Color.White
            );
    }
    public bool collisionTile(Tile tile)
    {
        bool horizontalCollision =
            tile.GetX() + Tile.tileSize > posX &&
            tile.GetX() < posX + attackSize;

        bool verticalCollision =
            tile.GetY() + Tile.tileSize > posX &&
            tile.GetY() < posY + attackSize;

        return horizontalCollision && verticalCollision;
    }

    public bool collisionWithCharacter(Character character)
    {
        bool horizontalCollision =
            character.GetX() + character.GetSize() > posX &&
            character.GetX() < posX + attackSize;

        bool verticalCollision =
            character.GetY() + character.GetSize() > posX &&
            character.GetY() < posY + attackSize;

        return horizontalCollision && verticalCollision;
    }
}