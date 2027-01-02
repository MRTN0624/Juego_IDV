using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;


public class Boomerang: Attack
{
    private float initialPos;

    private float maxPos;

    private bool changed;

    private bool direction;
    // Constructor -> Inicializa el boomerang
    public Boomerang(float x, float y, float sX, float sY, int direccion) : base(x, y, sX, sY)
    {
        attackSize = 20;
        color = Color.Red;
        initialPos = x;
        if (direccion == 0 || direccion == 1)
        {
            maxPos = x + 200;
            direction = true;
        }
        else
        {
            maxPos = x - 200;
            direction = false;
        }
        changed = false;
    }

    public override void Update(float fixedTimeStep, List<Enemy> personajes, List<Tile> tiles)
    {
        if (direction)
        {
            if (posX >= maxPos && !changed)
            {
                speedX = -speedX;
                changed = true;
            }
            else if (posX <= Player.GetInstance().GetX() + Player.GetInstance().GetSize() + 20 && changed)
            {
                active = false;
            }
        }
        else
        {
            if (posX <= maxPos && !changed)
            {
                speedX = -speedX;
                changed = true;
            }
            else if (posX >= Player.GetInstance().GetX() - Player.GetInstance().GetSize() && changed)
            {
                active = false;
            }
        }

        posX += speedX * fixedTimeStep;
        posY += speedY * fixedTimeStep;

        foreach (Enemy c in personajes)
        {
            if (collisionWithEnemy(c))
            {
                c.lossLife(10);
            }
        }

        foreach (Tile tile in tiles)
        {
            if (collisionTile(tile))
            {
                active = false;
            }
        }
    }

    public bool collisionTile(Tile tile)
    {
        bool horizontalCollision =
            tile.GetX() + tile.GetSize() > posX &&
            tile.GetX() < posX + attackSize;

        bool verticalCollision =
            tile.GetY() + tile.GetSize() > posY &&
            tile.GetY() < posY + attackSize;

        return horizontalCollision && verticalCollision;
    }
}
