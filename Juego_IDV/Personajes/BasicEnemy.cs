using System;
using System.Collections.Generic;
using System.Text;

public class BasicEnemy:Enemy
{
    float moveSpeed;
    public BasicEnemy(float x, float y, float sX) : base(x, y)
    {
        horizontalSpeed = sX;
        moveSpeed = sX;
        verticalSpeed = 0.0f;
    }

    public override void Update(float fixedTimeStep, List<Tile> groundTiles, List<Tile> wallTiles, Player player)
    {
        commonUpdate(fixedTimeStep, groundTiles, wallTiles, player);

        if (!isGrounded)
        {
            horizontalSpeed = 0;
            verticalSpeed = gravity;
        }

        else if (isGrounded)
        {
            if (horizontalSpeed <= 0)
            {
                horizontalSpeed = moveSpeed;
            }
            else
            {
                horizontalSpeed = -moveSpeed;
            }
            verticalSpeed = 0;
        }

        posX += horizontalSpeed * fixedTimeStep;
        posY += verticalSpeed * fixedTimeStep;
    }
}