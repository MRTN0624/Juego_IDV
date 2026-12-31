using System;
using System.Collections.Generic;
using System.Text;

public class JumpingEnemy:Enemy
{

    float moveSpeed;
    float jumpSpeed;
    public JumpingEnemy(float x, float y, float sX, float sY) : base(x, y)
    {
        horizontalSpeed = sX;
        moveSpeed = horizontalSpeed;
        verticalSpeed = sY;
        jumpSpeed = verticalSpeed;
    }

    public override void Update(float fixedTimeStep, List<Tile> groundTiles, List<Tile> wallTiles, Player player)
    {
        commonUpdate(fixedTimeStep, groundTiles, wallTiles, player);

        posX += horizontalSpeed * fixedTimeStep;

        // Inicia el salto únicamente desde el suelo
        if (!isGrounded)
        {
            verticalSpeed = jumpSpeed;
            isGrounded = false;
        }

        // Aplica la gravedad
        verticalSpeed += gravity * fixedTimeStep;

        // Actualiza la posición vertical
        posY += verticalSpeed * fixedTimeStep;
    }
}