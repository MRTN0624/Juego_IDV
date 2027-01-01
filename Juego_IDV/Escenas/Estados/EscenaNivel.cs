using Raylib_cs;
using System.Numerics;

// Estado jugable: conserva las entidades de la partida y su cámara.
public class EscenaNivel : IEstadoEscena
{

    // Instancia de los personajes
    private List<Enemy> enemies = new List<Enemy>();

    // Instancia de los objetos
    private List<Object> objects = new List<Object>();

    // Lista de proyectiles en el nivel
    private List<Attack> ataques = new List<Attack>();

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
        Player.InitPlayer(100.0f, Player.GroundY - 50, this);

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
            Player.GetInstance().ClearInput();

            // Pasa esta misma instancia para poder reanudarla.
            contexto.CambiarEstado(new MenuPausa(this));
        }
        else
        {
            Player.GetInstance().ReadInput();
        }
    }

    // Actualiza la partida únicamente mientras este estado está activo.
    public void FixedUpdate(ContextoEscena contexto, double fixedTimeStep)
    {
        // Update Method: el jugador encapsula su movimiento y colisiones.
        Player.GetInstance().Update((float)fixedTimeStep, level.GetPlatforms());

        foreach (Enemy enemy in enemies)
        {
            if (enemy.GetAlive()) enemy.Update((float)fixedTimeStep, level.GetGroundTiles(), level.GetWallTiles(), Player.GetInstance());
        }

        // Actualiza la visibilidad de los objetos
        foreach (Object objeto in objects)
        {
            if (objeto.GetVisible()) objeto.Update((float)fixedTimeStep);
        }

        // Actualiza la posición de los proyectiles
        foreach (Attack proyectil in ataques)
        {
            if (proyectil.GetActive()) proyectil.Update((float)fixedTimeStep, Player.GetInstance(), enemies, level.GetAllTiles());
        }

        UpdateCamera();

        // Al alcanzar la salida, la simulación pasa a la pantalla de victoria.
        if (level.CheckExit(Player.GetInstance()))
        {
            contexto.CambiarEstado(new PantallaVictoria());
        }
    }

    // Dibuja el mundo y el jugador utilizando las coordenadas de la cámara.
    public void Render()
    {
        Raylib.BeginMode2D(camera);

        level.Render();

        Player.GetInstance().Render();

        foreach (Enemy enemy in enemies)
        {
            if (enemy.GetAlive()) enemy.Render();
        }

        foreach (Object objecto in objects)
        {

            if (objecto.GetVisible()) objecto.Render();
        }

        foreach (Attack proyectil in ataques)
        {
            if (proyectil.GetActive()) proyectil.Render();
        }

        Raylib.EndMode2D();
    }

    // Sigue al jugador sin mostrar zonas fuera del nivel
    private void UpdateCamera()
    {
        // Calcula la mitad del área visible teniendo en cuenta el zoom
        float halfVisibleWidth = ScreenWidth / (2.0f * camera.Zoom);
        float halfVisibleHeight = ScreenHeight / (2.0f * camera.Zoom);

        // Obtiene el centro del jugador
        float playerCenterX = Player.GetInstance().GetX() + Player.GetInstance().GetSize() / 2.0f;
        float playerCenterY = Player.GetInstance().GetY() + Player.GetInstance().GetSize() / 2.0f;

        // Limita el objetivo de la cámara a los bordes del mundo
        float targetX = Math.Clamp(playerCenterX, halfVisibleWidth,
            GameLoop.WorldWidth - halfVisibleWidth);

        float targetY = Math.Clamp(playerCenterY, halfVisibleHeight,
            GameLoop.WorldHeight - halfVisibleHeight);

        // Centra la cámara sobre el objetivo limitado
        camera.Target = new Vector2(targetX, targetY);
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
