using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

public class Tile : GameObject
{
    private float posX; 
    private float posY;

    public const int size = 50;
    public Tile(int x, int y)
    {
        posX = x;
        posY = y;
        EstablecerRenderComponent(new RectangleRenderComponent(
            () => new Rectangle(posX, posY, size, size),
            () => Color.DarkGreen));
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
