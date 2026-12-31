using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;

public class Attack
{
    protected float posX;
    protected float posY;
    protected float speedX;
    protected float speedY;
    protected int attackSize;
    protected Color color;
    protected bool active;

    public Attack(float x, float y, float sX, float sY)
    {
        posX = x;
        posY = y;
        speedX = sX;
        speedY = sY;
        attackSize = 50;  
        color = Color.Gray;
        active = true;
    }

    public float GetX()
    {
        return posX;
    }

    public float GetY()
    {
        return posY;
    }

    public void Render()
    {
        Raylib.DrawRectangle(
            (int)posX,
            (int)posY,
            attackSize,
            attackSize,
            color
            );
    }

    public virtual void Update(float fixedTimeStep, Player player, List<Enemy> personajes, List<Tile> tiles)
    {

    }

    public virtual bool collisionWithEnemy(Enemy enemy)
    {
            bool horizontalCollision =
                enemy.GetX() + enemy.GetSize() > posX &&
                enemy.GetX() < posX + attackSize;

            bool verticalCollision =
                enemy.GetY() + enemy.GetSize() > posY &&
                enemy.GetY() < posY + attackSize;

            return horizontalCollision && verticalCollision;
    }

    public bool GetActive()
    {
        return active;
    }

}
