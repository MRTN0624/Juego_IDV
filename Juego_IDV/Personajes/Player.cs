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

    // State: el jugador conserva la lógica y delega su animación.
    private readonly ContextoJugador contextoJugador = new ContextoJugador();

    // Constructor -> Inicializa el personaje
    private Player(float x, float y, EscenaNivel niv): base(x,y,200.0f, 0.0f, 50, true, 50)
    {

        nivel = niv;

        moveDirection = 0;

        fisicas.InicializarApoyo(GroundY);
        jumpRequested = false;

        arm = 0;

        playable = true;
        EstablecerRenderComponent(new PlayerRenderComponent(this, contextoJugador));
    }

    public static void InitPlayer(float x, float y, EscenaNivel niv)
    {
        // Crea la instancia del jugador si todavía no existe.
        if (instance == null)
        {
            instance = new Player(x, y, niv);
        }
        else
        {
            // Reinicia la instancia existente para una nueva partida.
            instance.ResetPlayer(x, y, niv);
        }
    }

    // Reinicia el estado del jugador sin crear una nueva instancia.
    private void ResetPlayer(float x, float y, EscenaNivel niv)
    {
        // Actualiza la referencia al nivel actual.
        nivel = niv;

        // Reinicia el estado físico sin recrear el componente del Singleton.
        fisicas.Reiniciar(x, y, 200.0f, 0.0f);

        // Restablece la vida del personaje.
        life = 50;
        alive = true;

        // Restablece el movimiento y el salto.
        moveDirection = 0;
        fisicas.InicializarApoyo(GroundY);
        jumpRequested = false;

        // Elimina el arma equipada.
        arm = 0;

        // Restablece los controles y el temporizador de daño.
        playable = true;
        timer = 0.0f;

        // El Singleton conserva el objeto, pero no la animación anterior.
        contextoJugador.CambiarEstado(new AIdle());
    }

    public static Player GetInstance()
    {
        return instance; 
    }

    // ReadInput() -> Lee las entradas del personaje
    public void ReadInput()
    {
        
        if (playable && alive)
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

            // Registra la pulsación de la tecla Espacio para saltar.
            if (Raylib.IsKeyPressed(KeyboardKey.Space))
            {
                jumpRequested = true;
            }

            // Ejecuta el ataque con el arma equipada.
            if (Raylib.IsKeyPressed(KeyboardKey.Q))
            {
                ataque();
            }
        }
    }

    protected void ataque()
    {
        float speed = 0;
        float pos = fisicas.X;
        switch (arm)
        {
            case 1:
                if (fisicas.IsGrounded)
                {
                    if (moveDirection == -1)
                    {
                        speed = -1;
                        pos -= fisicas.Size;
                    }
                    else
                    {
                        speed = 1;
                        pos += fisicas.Size;
                    }
                    Attack espadazo = new Sword(pos, fisicas.Y, speed, 0);
                    nivel.addAttack(espadazo);
                    contextoJugador.CambiarEstado(new AAtaqueEspada());
                }
                break;
            case 2:
            if (moveDirection == -1)
            {
                speed = -500;
                pos -= fisicas.Size - 30;
            }
            else
            {
                speed = 500;
                pos += fisicas.Size;
            }
            Boomerang boomerang = new Boomerang(pos, fisicas.Y, speed, 0, moveDirection);
                nivel.addAttack(boomerang);
                contextoJugador.CambiarEstado(new AAtaqueBoomerang());
            break;
        case 3:
            if (moveDirection == -1)
            {
                speed = -500;
                pos -= fisicas.Size - 30;
            }
            else
            {
                speed = 500;
                pos += fisicas.Size;
            }

            if (nivel.IntentarDisparar(pos, fisicas.Y, speed, 0, true))
                contextoJugador.CambiarEstado(new AAtaqueDisparo());
            break;
        }
    }

    // Update() -> Actualiza el movimiento del personaje
    public void Update(float fixedTimeStep, List<Platform> platforms, List<Tile> groundTiles, List<Tile> wallTiles)
    {
        base.Update(groundTiles);
        if (!alive) return;

        if (!playable)
        {
            timer += fixedTimeStep;

            if (timer >= 0.5f)
            {
                playable = true;
                fisicas.EstablecerVelocidadHorizontal(200.0f);
            }
        }

        else timer = 0;

        if ((moveDirection == 1 || moveDirection == -1) && playable)
        {
            foreach (Tile wall in wallTiles) if (!CollisionWithWallTiles(wall)) fisicas.EstablecerVelocidadHorizontal(200.0f);
        }

        fisicas.MoverHorizontalmente(fixedTimeStep, moveDirection, wallTiles, GameLoop.WorldWidth);

        if (moveDirection == 0 && playable)
            fisicas.EstablecerVelocidadHorizontal(0.0f);

        if (jumpRequested)
            fisicas.Saltar(JumpSpeed);

        jumpRequested = false;

        fisicas.AplicarGravedad(fixedTimeStep);
        fisicas.MoverVerticalmente(fixedTimeStep, groundTiles);

        // Los estados reciben la posición y el apoyo ya actualizados.
        contextoJugador.Update(this, fixedTimeStep);
    }

    public bool EstaEnSuelo()
    {
        return fisicas.IsGrounded;
    }

    public bool PuedeControlarse()
    {
        return playable && alive;
    }

    // Resultado de la partida: el nivel decide cuándo mostrar la pantalla final.
    public void MostrarVictoria()
    {
        ClearInput();
        contextoJugador.CambiarEstado(new AVictoria());
    }

    public void MostrarDerrota()
    {
        ClearInput();
        contextoJugador.CambiarEstado(new ADerrota());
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
        if (!alive) return;

        playable = false;
        jumpRequested = false;
        lossLife(danho);
        moveDirection = direction;
        fisicas.EstablecerVelocidadHorizontal(300.0f);

        // La muerte debe detectarse en el mismo paso que el daño letal.
        if (life <= 0)
        {
            alive = false;
            // EscenaNivel seleccionará la pose de derrota y la pantalla final.
        }
        else
        {
            contextoJugador.CambiarEstado(new ADanio());
        }
    }

    public void ClearInput()
    {
        moveDirection = 0;
        jumpRequested = false;
    }

    public bool CollisionWithWallTiles(Tile tile)
    {
        return fisicas.IntersecaRectangulo(tile.GetX(), tile.GetY(),
            tile.GetSize(), tile.GetSize());
    }
}