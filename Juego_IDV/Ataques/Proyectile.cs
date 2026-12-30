using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public class Proyectile: Attack
{
    // Constructor -> Inicializa el proyectil
    public Proyectile(float x, float y, float sX, float sY): base(x, y, sX, sY)
    {
        attackSize = 10;
        color = Color.White;
    }

    public override void Update(float fixedTimeStep, Character[] personajes)
    {
        posX += speedX * fixedTimeStep;
        posY += speedY * fixedTimeStep;
        foreach (Character c in personajes)
        {
            if (collisionWithCharacter(c))
            {
                c.lossLife(10);
                active = false;
            }
                
        }
    }

    public override bool collisionWithCharacter(Character character)
    {
        if (character.GetAlly() == false)
        {
            bool horizontalCollision =
                character.GetX() + character.GetSize() > posX &&
                character.GetX() < posX + attackSize;

            bool verticalCollision =
                character.GetY() + character.GetSize() > posX &&
                character.GetY() < posY + attackSize;

            return horizontalCollision && verticalCollision;
        }
        else return false;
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

}