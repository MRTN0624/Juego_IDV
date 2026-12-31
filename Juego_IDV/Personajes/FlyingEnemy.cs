using System;
using System.Collections.Generic;
using System.Text;

public class FlyingEnemy:Enemy
{

    public FlyingEnemy(float x, float y, float sX, float sY) : base(x, y)
    {
        horizontalSpeed = sX;
        verticalSpeed = sY;
    }

    public override void Update(float fixedTimeStep, List<Tile> groundTiles, List<Tile> wallTiles, Player player)
    {
        commonUpdate(fixedTimeStep, groundTiles, wallTiles, player);

        //if (isGrounded) verticalSpeed = -verticalSpeed;

        posX += horizontalSpeed * fixedTimeStep;
        posY += verticalSpeed * fixedTimeStep;
    }
}