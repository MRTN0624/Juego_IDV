using Raylib_cs;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class Player: Character
{
    // Instancia única del jugador
    private static Player instance;

    // Dirección horizontal del jugador: -1 (izquierda), 0 (quieto), 1 (derecha)
    private int moveDirection;

    // Impulso inicial del salto (píxeles por segundo)
    private const float JumpSpeed = -650.0f;

    // Altura del suelo en coordenadas de pantalla
    public const float GroundY = 3720.0f;

    // Almacena una solicitud de salto
    private bool jumpRequested;

    // Almacena el arma del jugador
    private int arm; // 0 nada, 1 espada, 2 boomerang, 3 pistola

    // Referencia al GameLoop
    EscenaNivel nivel;

    // Indica si se pueden leer acciones
    private bool playable;

    private float timer;

    // Constructor -> Inicializa el personaje
    private Player(float x, float y, EscenaNivel niv): base(x,y,200.0f, 0.0f, 50, true, 50)
    {

        nivel = niv;

        moveDirection = 0;

        isGrounded = posY + characterSize >= GroundY;
        jumpRequested = false;

        arm = 0;

        playable = true;
    }

    public static void InitPlayer(float x, float y, EscenaNivel niv)
    {
        if (instance == null)
        {
            instance = new Player(x, y, niv);
        }
    }
    public static Player GetInstance()
    {
        return instance; 
    }

    // ReadInput() -> Lee las entradas del personaje
    public void ReadInput()
    {
        
        if (playable)
        {
            moveDirection = 0;
            if (Raylib.IsKeyDown(KeyboardKey.D) ||
                Raylib.IsKeyDown(KeyboardKey.Right))
            {
                moveDirection += 1;
            }

            if (Raylib.IsKeyDown(KeyboardKey.A) ||
                Raylib.IsKeyDown(KeyboardKey.Left))
            {
                moveDirection -= 1;
            }

            // Registra la pulsación del salto
            if (Raylib.IsKeyPressed(KeyboardKey.W) ||
               Raylib.IsKeyPressed(KeyboardKey.Up))
            {
                jumpRequested = true;
            }

            if (Raylib.IsKeyPressed(KeyboardKey.Enter))
            {
                ataque();
            }
        }
    }

    protected void ataque()
    {
        float speed = 0;
        float pos = posX;
        switch (arm)
        {
            case 1:
                if (isGrounded)
                {
                    if (moveDirection == -1)
                    {
                        speed = -1;
                        pos -= characterSize;
                    }
                    else
                    {
                        speed = 1;
                        pos += characterSize;
                    }
                    Attack espadazo = new Sword(pos, posY, speed, 0);
                    nivel.addAttack(espadazo);
                }
                break;
            case 2:
            if (moveDirection == -1)
            {
                speed = -500;
                pos -= characterSize - 30;
            }
            else
            {
                speed = 500;
                pos += characterSize;
            }
            Boomerang boomerang = new Boomerang(pos, posY, speed, 0, moveDirection);
                nivel.addAttack(boomerang);
            break;
        case 3:
            if (moveDirection == -1)
            {
                speed = -500;
                pos -= characterSize - 30;
            }
            else
            {
                speed = 500;
                pos += characterSize;
            }

            Proyectile proyectile = new Proyectile(pos, posY, speed, 0, true);
                nivel.addAttack(proyectile);
            break;
        }
    }

    // Update() -> Actualiza el movimiento del personaje
    public void Update(float fixedTimeStep, List<Platform> platforms)
    {
        base.Update();

        if (!playable)
        {
            timer += fixedTimeStep;

            if (timer >= 0.5f)
            {
                playable = true;
                horizontalSpeed = 200;
            }
        }

        else timer = 0;

        if ((moveDirection == 1 || moveDirection == -1) && playable) horizontalSpeed = 200;
        // Movimiento horizontal
        posX += moveDirection * horizontalSpeed * fixedTimeStep;
        
        // Movimiento horizontal de acuerdo a los límites horizontales del escenario
        posX = Math.Clamp(posX, 0.0f, GameLoop.WorldWidth - characterSize);

        if (moveDirection == 0 && playable) horizontalSpeed = 0;

        // Inicia el salto únicamente desde el suelo
        if (jumpRequested && isGrounded)
        {
            verticalSpeed = JumpSpeed;
            isGrounded = false;
        }

        // Consume la solicitud de salto
        jumpRequested = false;

        // Aplica la gravedad
        verticalSpeed += gravity * fixedTimeStep;

        // Guarda la posición vertical anterior para detectar aterrizajes
        float previousY = posY;

        // Actualiza la posición vertical
        posY += verticalSpeed * fixedTimeStep;

        // Comprueba si el jugador aterriza sobre alguna plataforma
        if (verticalSpeed >= 0.0f)
        {
            foreach (Platform platform in platforms)
            {
                // Comprueba si el jugador coincide horizontalmente con la plataforma
                bool horizontalCollision =
                    posX + characterSize > platform.GetX() &&
                    posX < platform.GetX() + platform.GetWidth();

                // Comprueba si los pies cruzan la superficie desde arriba
                bool verticalCollision =
                    previousY + characterSize <= platform.GetY() &&
                    posY + characterSize >= platform.GetY();

                if (horizontalCollision && verticalCollision)
                {
                    // Coloca al jugador encima de la plataforma
                    posY = platform.GetY() - characterSize;

                    // Detiene la caída y permite volver a saltar
                    verticalSpeed = 0.0f;
                    isGrounded = true;

                    break;
                }
            }
        }

        // Detecta la colisión con el suelo al caer
        if (verticalSpeed >= 0.0f &&
            posY + characterSize >= GroundY)
        {
            posY = GroundY - characterSize;
            verticalSpeed = 0.0f;
            isGrounded = true;
        }        
    }

    // Render() -> Dibuja al jugador
    public void Render()
    {
        // Dibuja al personaje como un cuadrado azul
        Raylib.DrawRectangle(
            (int)posX,
            (int)posY,
            characterSize,
            characterSize,
            Color.Blue
        );
    }

    public void obteinArm(int arma)
    {
        if (arma != 0) arm = arma;
        else
        {
            life += 25;
            if (life > 50) life = 50;
        }
    }

    public int GetDirection()
    {
        return moveDirection;
    }

    public void RecibirDanho(int direction, int danho)
    {
        playable = false;
        lossLife(danho);
        moveDirection = direction;
        horizontalSpeed = 300.0f;
    }

    public void ClearInput()
    {
        moveDirection = 0;
        jumpRequested = false;
    }
}