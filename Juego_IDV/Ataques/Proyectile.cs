using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public class Proyectile: Attack
{

    // Aliado o enemigo
    private bool ally;
    // Cada instancia se construye una sola vez en la reserva.
    internal Proyectile() : base(0, 0, 0, 0)
    {
        attackSize = 10;
        color = Color.White;
        active = false;
    }

    internal void Reactivar(float x, float y, float sX, float sY, bool aliado)
    {
        posX = x;
        posY = y;
        speedX = sX;
        speedY = sY;
        ally = aliado;
        active = true;
    }

    internal void Desactivar()
    {
        active = false;
    }

    public override void Update(float fixedTimeStep, List<Enemy> enemies, List<Tile> tiles)
    {
        if (!active) return;

        posX += speedX * fixedTimeStep;
        posY += speedY * fixedTimeStep;

        // Al salir del mundo o impactar, la plaza vuelve a estar disponible.
        if (posX < -attackSize || posX > GameLoop.WorldWidth ||
            posY < -attackSize || posY > GameLoop.WorldHeight)
        {
            Desactivar();
            return;
        }

        if (Player.GetInstance().GetAlive() && collisionWithPlayer(Player.GetInstance()))
        {
            Player.GetInstance().RecibirDanho(1, 5);
            Desactivar();
            return;
        }

        foreach (Enemy c in enemies)
        {
            if (c.GetAlive() && collisionWithEnemy(c))
            {
                c.lossLife(10);
                Desactivar();
                return;
            }
        }

        foreach (Tile tile in tiles)
        {
            if (collisionTile(tile))
            {
                Desactivar();
                return;
            }
        }
    }

    public bool collisionWithPlayer(Player character)
    {
        if (ally == false)
        {
            bool horizontalCollision =
                character.GetX() + character.GetSize() > posX &&
                character.GetX() < posX + attackSize;

            bool verticalCollision =
                character.GetY() + character.GetSize() > posY &&
                character.GetY() < posY + attackSize;

            return horizontalCollision && verticalCollision;
        }
        else return false;
    }

    public override bool collisionWithEnemy(Enemy enemy)
    {
        if (ally == true)
        {
            bool horizontalCollision =
                enemy.GetX() + enemy.GetSize() > posX &&
                enemy.GetX() < posX + attackSize;

            bool verticalCollision =
                enemy.GetY() + enemy.GetSize() > posY &&
                enemy.GetY() < posY + attackSize;

            return horizontalCollision && verticalCollision;
        }
        else return false;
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