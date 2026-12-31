using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;


public class Sword:Attack
{
    protected float timer;

    protected int direction;
    public Sword(float x, float y, float sX, float sY) : base(x, y, sX, sY)
    {
        attackSize = 50;
        color = Color.Gray;
        direction = (int)sX;
    }

    public override void Update(float fixedTimeStep, Player player, List<Enemy> personajes, List<Tile> tiles)
    {
        timer += fixedTimeStep;

        if (timer >= 0.5f)
        {
            active = false;
            return;
        }

        posX += direction * personajes[0].GetSpeedX() * fixedTimeStep;
        posY += direction * personajes[0].GetSpeedY() * fixedTimeStep;
        foreach (Enemy c in personajes)
        {
            if (collisionWithEnemy(c))
            {
                c.lossLife(10);
                active = false;
            }
        }
    }
}
