using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

public class Tile
{
    public float posX; 
    public float posY;

    private const int size = 50;
    public Tile(int x, int y)
    {
        posX = x;
        posY = y;
    }

    public void Render()
    {
        Raylib.DrawRectangle(
            (int)posX,
            (int)posY,
            size,
            size,
            Color.DarkGreen
    );
    }

    public float GetX()
    {
        return posX;
    }

    public float GetY()
    {
        return posY;
    }

    public int GetSize()
    {
        return size;
    }
}
