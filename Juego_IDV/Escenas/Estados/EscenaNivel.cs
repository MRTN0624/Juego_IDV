using Raylib_cs;
using System.Numerics;

// Estado jugable: conserva las entidades de la partida y su cámara.
public class EscenaNivel : IEstadoEscena
{
    // Instancia del protagonista del videojuego
    private Player player;

    // Instancia del nivel
    private Level level;

    // Cámara
    private Camera2D camera;

    // Ancho y alto de pantalla
    private const int ScreenWidth = 1080;
    private const int ScreenHeight = 1920;

    // Inicializa una nueva partida con los parámetros originales.
    public EscenaNivel()
    {
        // Inicializar personaje en la partida
        player = new Player(100.0f, Player.GroundY - Player.PlayerSize);

        // Inicializar el nivel
        level = new Level(GameLoop.WorldWidth, GameLoop.WorldHeight);

        // Inicializar la cámara
        camera = new Camera2D();

        camera.Offset = new Vector2(ScreenWidth / 2.0f, ScreenHeight / 2.0f);

        camera.Rotation = 0.0f;

        camera.Zoom = 1.1f;

        // Sitúa la cámara correctamente antes del primer fotograma
        UpdateCamera();
    }

    // Procesa la pausa o delega los controles en el jugador.
    public void ReadInput(ContextoEscena contexto)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.Escape))
        {
            // Descarta las entradas pendientes antes de detener la partida.
            player.ClearInput();

            // Pasa esta misma instancia para poder reanudarla.
            contexto.CambiarEstado(new MenuPausa(this));
        }
        else
        {
            player.ReadInput();
        }
    }

    // Actualiza la partida únicamente mientras este estado está activo.
    public void FixedUpdate(ContextoEscena contexto, double fixedTimeStep)
    {
        // Update Method: el jugador encapsula su movimiento y colisiones.
        player.Update((float)fixedTimeStep, level.GetPlatforms());

        UpdateCamera();

        // Al alcanzar la salida, la simulación pasa a la pantalla de victoria.
        if (level.CheckExit(player))
        {
            contexto.CambiarEstado(new PantallaVictoria());
        }
    }

    // Dibuja el mundo y el jugador utilizando las coordenadas de la cámara.
    public void Render()
    {
        Raylib.BeginMode2D(camera);

        level.Render();

        player.Render();

        Raylib.EndMode2D();
    }

    // Sigue al jugador sin mostrar zonas fuera del nivel
    private void UpdateCamera()
    {
        // Calcula la mitad del área visible teniendo en cuenta el zoom
        float halfVisibleWidth = ScreenWidth / (2.0f * camera.Zoom);
        float halfVisibleHeight = ScreenHeight / (2.0f * camera.Zoom);

        // Obtiene el centro del jugador
        float playerCenterX = player.GetX() + Player.PlayerSize / 2.0f;
        float playerCenterY = player.GetY() + Player.PlayerSize / 2.0f;

        // Limita el objetivo de la cámara a los bordes del mundo
        float targetX = Math.Clamp(playerCenterX, halfVisibleWidth,
            GameLoop.WorldWidth - halfVisibleWidth);

        float targetY = Math.Clamp(playerCenterY, halfVisibleHeight,
            GameLoop.WorldHeight - halfVisibleHeight);

        // Centra la cámara sobre el objetivo limitado
        camera.Target = new Vector2(targetX, targetY);
    }
}
