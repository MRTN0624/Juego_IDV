using System;
using System.Collections.Generic;
using System.Text;

public class ShooterEnemy:Enemy
{
    float shootSpeed; // en segundos

    float bulletSpeedX;

    float bulletSpeedY;

    float timer;

    GameLoop loop;

    public ShooterEnemy(float x, float y, float sS, float shX, float shY, GameLoop bucle) : base(x, y)
    {
        horizontalSpeed = 0;
        verticalSpeed = 0;
        shootSpeed = sS;
        bulletSpeedX = shX;
        bulletSpeedY = shY;
        loop = bucle;
    }

    public override void Update(float fixedTimeStep, List<Tile> groundTiles, List<Tile> wallTiles, Player player)
    {
        commonUpdate(fixedTimeStep, groundTiles, wallTiles, player);

        timer += fixedTimeStep;

        if (timer > shootSpeed)
        {
            timer = 0;
            //disparar
            float pos = posX;
            if (bulletSpeedX < 0)
            {
                pos -= characterSize - 30;
            }
            else
            {
                pos += characterSize;
            }

            Proyectile proyectile = new Proyectile(pos, posY, bulletSpeedX, bulletSpeedY, false);
            loop.addAttack(proyectile);
        }
    }
}