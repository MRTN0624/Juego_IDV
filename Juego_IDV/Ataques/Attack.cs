using System;
using System.Collections.Generic;
using System.Text;

public class Attack
{
    protected float posX;
    protected float posY;
    protected float speedX;
    protected float speedY;
    protected int attackSize;
    protected Attack(float x, float y, float sX, float sY, int size)
    {
        posX = x;
        posY = y;
        speedX = sX;
        speedY = sY;
        attackSize = size;  
    }

    public float GetX()
    {
        return posX;
    }

    public float GetY()
    {
        return posY;
    }

}
