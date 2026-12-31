using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

public class Character
{
    // Posición horizontal del jugador
    protected float posX;

    // Posición vertical del jugador
    protected float posY;

    // Velocidad horizontal
    protected float horizontalSpeed;

    // Velocidad vertical (píxeles por segundo)
    protected float verticalSpeed;

    // Aceleración de la gravedad (píxeles por segundo al cuadrado)
    protected float gravity;

    // Tamaño del personaje
    protected int characterSize;

    // Vida del jugador
    protected int life;

    // Estado de vivo
    protected bool alive;


    // Indica si el jugador está apoyado en el suelo
    protected bool isGrounded;

    public Character(float x, float y, float speedX, float speedY, int size, bool gravityAffects, int vida)
    {
        posX = x;
        posY = y;
        horizontalSpeed = speedX;
        verticalSpeed = speedY;
        characterSize = size;
        if (gravityAffects) gravity = 900.0f;
        else gravity = 0.0f;
        life = vida;
        alive = true;
        isGrounded = false;
    }

    protected void Update()
    {
        if (life <= 0)
        {
            alive = false;
        }
    }

    public float GetX()
    {
        return posX;
    }

    public float GetY()
    {
        return posY;
    }

    public float GetSpeedX()
    {
        return horizontalSpeed;
    }

    public float GetSpeedY()
    {
        return verticalSpeed;
    }

    public int GetSize()
    {
        return characterSize;
    }

    public bool GetAlive()
    {
        return alive;
    }

    public void lossLife(int danho)
    {
        life -= danho;
        Console.WriteLine(life.ToString());
    }
}
