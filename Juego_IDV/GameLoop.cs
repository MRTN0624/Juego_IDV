using Raylib_cs;
using System.Numerics;

public class GameLoop
{
    // Instancia del protagonista del videojuego
    private Player player = null!;

    // Instancia de los personajes
    private List<Enemy> enemies = new List<Enemy>();

    // Instancia de los objetos
    private List<Object> objects = new List<Object>();

    // Lista de proyectiles en el nivel
    private List<Attack> ataques = new List<Attack>();

    // La instancia del nivel
    private Level level = null!;

    // La cámara
    private Camera2D camera; 

    // Superficie de dibujo que conserva la proporción vertical del juego
    private RenderTexture2D gameTexture;

    // Duración de cada paso fijo de simulación (60 Hz)
    private const double FixedTimeStep = 1.0 / 60.0;

    // Límite de tiempo que puede acumularse por fotograma
    private const double MaxFrameTime = 0.25;

    // Ancho de pantalla
    private const int ScreenWidth = 1080;

    // Alto de pantalla
    private const int ScreenHeight = 1920;    

    // Límites del mundo
    public const int WorldWidth = 1080;
    public const int WorldHeight = 3840;

    // Indica si el jugador ha completado el nivel
    private bool levelCompleted = false;

    // Run() -> Comienza la ejecución del videojuego
    public void Run()
    {
        // Init() -> Inicializamos la ventana
        Init();

        // Guarda el instante inicial de referencia
        double lastTime = Raylib.GetTime();

        // Acumula el tiempo pendiente de procesar en la simulación fija
        double lag = 0.0;

        // Mientras no se solicite cerrar la ventana,
        // el videojuego continúa ejecutándose
        while (!Raylib.WindowShouldClose())
        {
            // Obtiene el tiempo actual
            double currentTime = Raylib.GetTime();

            // Calcula el tiempo transcurrido desde la última iteración
            double deltaTime = currentTime - lastTime;

            // Actualiza la referencia temporal para la siguiente iteración
            lastTime = currentTime;

            // Evita procesar demasiado tiempo tras una pausa larga
            if (deltaTime > MaxFrameTime)
            {
                deltaTime = MaxFrameTime;
            }

            // Añade el tiempo transcurrido al acumulador
            lag += deltaTime;

            // Alterna entre modo ventana y pantalla completa
            if (Raylib.IsKeyPressed(KeyboardKey.F11))
            {
                Raylib.ToggleFullscreen();
            }

            // Lee las entradas del jugador
            ReadInput();

            // Mientras haya tiempo suficiente para un paso fijo de simulación
            while (lag >= FixedTimeStep)
            {
                // Actualiza la simulación utilizando un intervalo constante
                FixedUpdate(FixedTimeStep);

                // Descuenta el tiempo de simulación que acabamos de procesar
                lag -= FixedTimeStep;
            }

            // Dibuja el estado actual del videojuego
            Render();
        }

        // Libera la superficie de dibujo del juego
        Raylib.UnloadRenderTexture(gameTexture);

        // Cierra la ventana y libera los recursos de Raylib
        Raylib.CloseWindow();
    }

    // Init() -> Inicializa la ventana del videojuego
    private void Init()
    {
        // Permite cambiar el tamaño de la ventana
        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);

        // Crea la ventana con una resolución de 1080x1920
        Raylib.InitWindow(ScreenWidth / 2, ScreenHeight / 2, "Juego IDV");

        // Crea la superficie de dibujo con la resolución interna del juego
        gameTexture = Raylib.LoadRenderTexture(ScreenWidth, ScreenHeight);

        // Establece una frecuencia objetivo de 60 fotogramas por segundo
        Raylib.SetTargetFPS(60);

        // Inicializar personaje en la partida
        player = new Player(100.0f, Player.GroundY - 200, this);

        // Inicializar enemigos
        //enemies.Add(new BasicEnemy(800, 3670, -75));
        //enemies.Add(new FlyingEnemy(800, 3670, -75, -75));
        //enemies.Add(new JumpingEnemy(800, 3670, -45, -750));
        //enemies.Add(new ShooterEnemy(800, 3670, 2, -50, 0, this));

        // Inicializar objetos
        //objects.Add(new Object(500.0f, Player.GroundY - player.GetSize() - 50, player, 0));
        //objects.Add(new Object(600.0f, Player.GroundY - player.GetSize() - 50, player, 1));
        //objects.Add(new Object(700.0f, Player.GroundY - player.GetSize() - 50, player, 2));
        //objects.Add(new Object(400.0f, Player.GroundY - player.GetSize() - 50, player, 3));

        // Inicializar enemigos

        // Inicializar el nivel
        level = new Level(WorldWidth, WorldHeight);

        // Inicializar la cámara
        camera = new Camera2D();

        camera.Offset = new Vector2(ScreenWidth / 2.0f, ScreenHeight / 2.0f);

        camera.Rotation = 0.0f;
        
        camera.Zoom = 1.1f;

        // Sitúa la cámara correctamente antes del primer fotograma
        UpdateCamera();
    }

    // ReadInput() -> Lee las entradas del teclado
    private void ReadInput()
    {
        // Permite reiniciar el nivel cuando se ha completado
        if (levelCompleted)
        {
            if (Raylib.IsKeyPressed(KeyboardKey.R))
            {
                RestartLevel();
            }

            return;
        }

        // Delega la lectura de controles en player
        player.ReadInput();
    }

    // FixedUpdate() -> Actualiza la simulación con un tiempo fijo
    private void FixedUpdate(double fixedTimeStep)
    {
        // Detiene la simulación cuando se completa el nivel
        if (levelCompleted)
        {
            return;
        }

        // Actualiza al jugador utilizando las plataformas del nivel
        player.Update((float)fixedTimeStep, level.GetPlatforms());

        foreach (Enemy enemy in enemies)
        {
            if (enemy.GetAlive()) enemy.Update((float)fixedTimeStep, level.GetGroundTiles(), level.GetWallTiles(), player);
        }

        // Actualiza la visibilidad de los objetos
        foreach (Object objeto in objects)
        {
            if (objeto.GetVisible()) objeto.Update((float)fixedTimeStep);
        }

        // Actualiza la posición de los proyectiles
        foreach (Attack proyectil in ataques)
        {
            if (proyectil.GetActive()) proyectil.Update((float)fixedTimeStep, player, enemies, level.GetAllTiles());
        }

        // Comprueba si el jugador ha alcanzado la puerta
        if (level.CheckExit(player))
        {
            levelCompleted = true;
        }

        // Actualizar objetivo de la cámara
        UpdateCamera();
    }

    // UpdateCamera() -> Sigue al jugador sin mostrar zonas fuera del nivel
    private void UpdateCamera()
    {
        // Calcula la mitad del área visible teniendo en cuenta el zoom
        float halfVisibleWidth = ScreenWidth / (2.0f * camera.Zoom);
        float halfVisibleHeight = ScreenHeight / (2.0f * camera.Zoom);

        // Obtiene el centro del jugador
        float playerCenterX = player.GetX() + player.GetSize() / 2.0f;
        float playerCenterY = player.GetY() + player.GetSize() / 2.0f;

        // Limita el objetivo de la cámara a los bordes del mundo
        float targetX = Math.Clamp(playerCenterX, halfVisibleWidth, WorldWidth - halfVisibleWidth);
        float targetY = Math.Clamp(playerCenterY, halfVisibleHeight, WorldHeight - halfVisibleHeight);

        // Centra la cámara sobre el objetivo limitado
        camera.Target = new Vector2(targetX, targetY);
    }

    // Render() -> Dibuja los elementos del videojuego
    private void Render()
    {
        // Dibuja primero el juego a su resolución vertical original
        Raylib.BeginTextureMode(gameTexture);

        // Limpia la pantalla utilizando un fondo negro
        Raylib.ClearBackground(Color.Black);

        // Se dibujan elementos
        Raylib.BeginMode2D(camera);         

        // Se dibujan las plataformas del nivel
        level.Render();

        // Delega el dibujo del protagonista en player
        player.Render();

        foreach (Enemy enemy in enemies)
        {
            if (enemy.GetAlive()) enemy.Render();
        }

        foreach (Object objecto in objects) {

            if (objecto.GetVisible()) objecto.Render();
        }

        foreach (Attack proyectil in ataques)
        {
            if (proyectil.GetActive()) proyectil.Render();
        }

        // Se dejan de dibujar elementos
        Raylib.EndMode2D();

        // Muestra los FPS actuales en pantalla
        Raylib.DrawText(
            $"{Raylib.GetFPS()} FPS",
            ScreenWidth - 90,
            ScreenHeight - 30,
            20,
            Color.White
        );

        // Muestra el mensaje de victoria cuando se completa el nivel
        if (levelCompleted)
        {
            string victoryText = "¡Nivel completado!";
            string restartText = "Pulsa R para reiniciar el nivel";

            int victoryFontSize = 50;
            int restartFontSize = 30;

            // Calcula la posición horizontal para centrar los textos
            int victoryX = (ScreenWidth - Raylib.MeasureText(victoryText, victoryFontSize)) / 2;
            int restartX = (ScreenWidth - Raylib.MeasureText(restartText, restartFontSize)) / 2;

            // Dibuja un fondo oscuro semitransparente
            Raylib.DrawRectangle(
                0,
                0,
                ScreenWidth,
                ScreenHeight,
                new Color(0, 0, 0, 180)
            );

            // Dibuja el mensaje de victoria
            Raylib.DrawText(
                victoryText,
                victoryX,
                ScreenHeight / 2 - 60,
                victoryFontSize,
                Color.Yellow
            );

            // Dibuja las instrucciones para reiniciar
            Raylib.DrawText(
                restartText,
                restartX,
                ScreenHeight / 2 + 20,
                restartFontSize,
                Color.White
            );
        }

        // Termina el dibujo en la superficie vertical del juego
        Raylib.EndTextureMode();

        // Calcula el tamaño disponible y mantiene la proporción 9:16
        int windowWidth = Raylib.GetScreenWidth();
        int windowHeight = Raylib.GetScreenHeight();
        float scale = Math.Min((float)windowWidth / ScreenWidth, (float)windowHeight / ScreenHeight);
        float drawWidth = ScreenWidth * scale;
        float drawHeight = ScreenHeight * scale;
        float drawX = (windowWidth - drawWidth) / 2.0f;
        float drawY = (windowHeight - drawHeight) / 2.0f;

        // Inicia el proceso de dibujo del fotograma
        Raylib.BeginDrawing();

        // Dibuja las bandas negras fuera del área vertical del juego
        Raylib.ClearBackground(Color.Black);

        // Adapta la imagen del juego al tamaño de la ventana sin deformarla
        Raylib.DrawTexturePro(
            gameTexture.Texture,
            new Rectangle(0, 0, ScreenWidth, -ScreenHeight),
            new Rectangle(drawX, drawY, drawWidth, drawHeight),
            Vector2.Zero,
            0.0f,
            Color.White
        );

        // Finaliza el dibujo y presenta el fotograma
        Raylib.EndDrawing();
    }

    // RestartLevel() -> Reinicia el nivel y devuelve al jugador al inicio
    private void RestartLevel()
    {
        // Crea nuevamente al jugador en su posición inicial
        player = new Player(100.0f, Player.GroundY - player.GetSize(), this);

        // Reestablece el estado de la partida
        levelCompleted = false;

        // Actualiza la cámara para mostrar la posición inicial
        UpdateCamera();
    }

    public void addAttack(Attack proyectil)
    {
        ataques.Add(proyectil);
    }

    public void removeAttack(Attack proyectil)
    {
        ataques.Remove(proyectil);
    }
}