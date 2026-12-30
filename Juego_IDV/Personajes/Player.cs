using Raylib_cs;

public class Player: Character
{

    // Dirección horizontal del jugador: -1 (izquierda), 0 (quieto), 1 (derecha)
    private int moveDirection;

    // Impulso inicial del salto (píxeles por segundo)
    private const float JumpSpeed = -650.0f;

    // Altura del suelo en coordenadas de pantalla
    public const float GroundY = 3720.0f;

    // Indica si el jugador está apoyado en el suelo
    private bool isGrounded;

    // Almacena una solicitud de salto
    private bool jumpRequested;

    // Almacena el arma del jugador
    private int arm; // 0 nada, 1 espada, 2 boomerang, 3 pistola

    // Referencia al GameLoop
    GameLoop gameLoop;

    // Constructor -> Inicializa el personaje
    public Player(float x, float y, GameLoop bucle): base(x,y,200.0f, 0.0f, 50, true, 50)
    {

        gameLoop = bucle;

        moveDirection = 0;

        isGrounded = posY + characterSize >= GroundY;
        jumpRequested = false;

        arm = 0;
    }

    // ReadInput() -> Lee las entradas del personaje
    public void ReadInput()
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

        if (Raylib.IsKeyPressed(KeyboardKey.Enter)){
            ataque();
        }
    }

    protected void ataque()
    {
        switch (arm)
        {
            case 1:
                break;
            case 2:
                break;
            case 3:
                float speed = 0;
                if (moveDirection == -1) speed = -500;
                else speed = 500;
                Proyectile proyectile = new Proyectile(posX, posY, speed, 0, 10);
                gameLoop.addAttack(proyectile);
                break;
        }
    }

    // Update() -> Actualiza el movimiento del personaje
    public void Update(float fixedTimeStep, List<Platform> platforms)
    {
        base.Update();
        // Movimiento horizontal
        posX += moveDirection * horizontalSpeed * fixedTimeStep;
        
        // Movimiento horizontal de acuerdo a los límites horizontales del escenario
        posX = Math.Clamp(posX, 0.0f, GameLoop.WorldWidth - characterSize);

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
        else life += 25;
    }
}