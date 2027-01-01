using Raylib_cs;
using System.Numerics;

// Controla la ventana, el tiempo de simulación y la presentación de los fotogramas.
public class GameLoop
{
    // Contexto del patrón State para gestionar las escenas
    private ContextoEscena contextoEscena = new ContextoEscena();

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

    // Límites del mundo compartidos con EscenaNivel y Player
    public const int WorldWidth = 1080;
    public const int WorldHeight = 3840;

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
        while (!Raylib.WindowShouldClose() && !contextoEscena.SalidaSolicitada)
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

            // Lee las entradas
            ReadInput();

            // Si el menú solicita salir, termina el bucle y libera los recursos.
            if (contextoEscena.SalidaSolicitada)
            {
                break;
            }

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

        // Guarda cualquier cambio pendiente al cerrar por X o por la ventana.
        contextoEscena.GuardarProgreso();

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

        // Crea la ventana con una resolución de 540x960
        Raylib.InitWindow(ScreenWidth / 2, ScreenHeight / 2, "Juego IDV");

        // Desactiva la salida global por teclado; ESC se reserva para la pausa.
        Raylib.SetExitKey(KeyboardKey.Null);

        // Crea la superficie de dibujo con la resolución interna del juego
        gameTexture = Raylib.LoadRenderTexture(ScreenWidth, ScreenHeight);

        // Establece una frecuencia objetivo de 60 fotogramas por segundo
        Raylib.SetTargetFPS(60);

    }

    // Delega la lectura de entradas en el contexto
    private void ReadInput()
    {
        contextoEscena.ReadInput();
    }

    // Delega la actualización de la simulación en el contexto
    private void FixedUpdate(double fixedTimeStep)
    {
        contextoEscena.FixedUpdate(fixedTimeStep);
    }

    // Dibuja la escena actual del videojuego
    private void Render()
    {
        // Dibuja primero el juego a su resolución vertical original
        Raylib.BeginTextureMode(gameTexture);

        // Limpia la pantalla utilizando un fondo negro
        Raylib.ClearBackground(Color.Black);

        // Delega el dibujado en el contexto de escenas
        contextoEscena.Render();

        // Muestra los FPS actuales en pantalla
        Raylib.DrawText(
            $"{Raylib.GetFPS()} FPS",
            ScreenWidth - 90,
            ScreenHeight - 30,
            20,
            Color.White
        );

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
}
