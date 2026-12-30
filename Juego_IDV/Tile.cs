using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

public class Tile
{
    public int posX; 
    public int posY;

    public const int tileSize = 32;
    public Tile(int x, int y)
    {
        posX = x;
        posY = y;
    }

    public void Render()
    {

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
