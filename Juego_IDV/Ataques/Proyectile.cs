using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public class Proyectile: Attack
{

    // Aliado o enemigo
    private bool ally;
    // Constructor -> Inicializa el proyectil
    public Proyectile(float x, float y, float sX, float sY, bool tu): base(x, y, sX, sY)
    {
        attackSize = 10;
        color = Color.White;
        ally = tu;
    }

    public override void Update(float fixedTimeStep, Player player, List<Enemy> enemies, List<Tile> tiles)
    {
        posX += speedX * fixedTimeStep;
        posY += speedY * fixedTimeStep;

        if (collisionWithPlayer(player))
        {
            player.RecibirDanho(1, 5);
        }

        foreach (Enemy c in enemies)
        {
            if (collisionWithEnemy(c))
            {
                Console.WriteLine("Colision hay");
                c.lossLife(10);
                active = false;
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

    public bool collisionWithPlayer(Player character)
    {
        if (ally == false)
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