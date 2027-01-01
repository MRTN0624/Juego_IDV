using Raylib_cs;
using System.Numerics;

// Estado jugable: conserva las entidades de la partida y su cámara.
public class EscenaNivel : IEstadoEscena
{

    // Instancia de los personajes
    protected readonly List<Enemy> enemies = new List<Enemy>();

    // Instancia de los objetos
    protected readonly List<Object> objects = new List<Object>();

    // Ataques no reutilizados: espada y boomerang.
    protected readonly List<Attack> ataques = new List<Attack>();

    // Object Pool compartido por los disparos del jugador y los enemigos.
    protected readonly ProyectilePool poolProyectiles = new ProyectilePool(32);

    // Identidad del nivel para conservarla al ganar o perder.
    private readonly int numeroNivel;
    private readonly bool laboratorio;
    private Level level;

    // Cámara
    private Camera2D camera;

    // Conserva unos instantes la pose final antes de cambiar de escena.
    private IEstadoEscena? escenaResultado;
    private double tiempoResultado;
    private const double DuracionResultado = 0.65;

    // Ancho y alto de pantalla
    private const int ScreenWidth = 1080;
    private const int ScreenHeight = 1920;

    // Inicializa una nueva partida con los parámetros originales.
    public EscenaNivel(int numeroNivel = 1) : this(numeroNivel, false) { }

    // La subclase de pruebas utiliza la misma simulación con un escenario vacío.
    protected EscenaNivel(int numeroNivel, bool laboratorio)
    {
        if (numeroNivel < 1 || numeroNivel > ContextoEscena.TotalNiveles)
            throw new ArgumentOutOfRangeException(nameof(numeroNivel));
        this.numeroNivel = numeroNivel;
        this.laboratorio = laboratorio;
        // Inicializar personaje en la partida
        Player.InitPlayer(100.0f, Player.GroundY - 50, this);

        // El nivel comienza sin enemigos ni recogibles.
        // EscenaPruebas conserva la generación bajo demanda.

        // Inicializar el nivel
        level = new Level(GameLoop.WorldWidth, GameLoop.WorldHeight, laboratorio, numeroNivel);

        // Inicializar la cámara
        camera = new Camera2D();

        camera.Offset = new Vector2(ScreenWidth / 2.0f, ScreenHeight / 2.0f);

        camera.Rotation = 0.0f;

        camera.Zoom = 1.1f;

        // Sitúa la cámara correctamente antes del primer fotograma
        UpdateCamera();
    }

    // Procesa la pausa o delega los controles en el jugador.
    public virtual void ReadInput(ContextoEscena contexto)
    {
        if (escenaResultado != null) return;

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
    public virtual void FixedUpdate(ContextoEscena contexto, double fixedTimeStep)
    {
        if (escenaResultado != null)
        {
            tiempoResultado += fixedTimeStep;
            if (tiempoResultado >= DuracionResultado)
                contexto.CambiarEstado(escenaResultado);
            return;
        }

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

        // Cada entidad actualiza su propio comportamiento (Update Method).
        // Se obtiene la colección de tiles una sola vez, si hay ataques activos.
        List<Tile>? tilesAtaques = null;
        foreach (Attack ataque in ataques)
        {
            if (ataque.GetActive())
            {
                tilesAtaques ??= level.GetAllTiles();
                ataque.Update((float)fixedTimeStep, Player.GetInstance(), enemies, tilesAtaques);
            }
        }

        ataques.RemoveAll(a => !a.GetActive());
        if (poolProyectiles.Activos > 0)
        {
            tilesAtaques ??= level.GetAllTiles();
            poolProyectiles.Update((float)fixedTimeStep, Player.GetInstance(), enemies, tilesAtaques);
        }

        UpdateCamera();

        ComprobarResultado(contexto);
    }

    protected virtual void ComprobarResultado(ContextoEscena contexto)
    {
        // La derrota tiene prioridad si se alcanza la salida y se muere
        // en el mismo paso de simulación.
        Player jugador = Player.GetInstance();
        if (!jugador.GetAlive())
        {
            jugador.MostrarDerrota();
            escenaResultado = new PantallaGameOver(numeroNivel);
        }
        else if (level.CheckExit(jugador))
        {
            jugador.MostrarVictoria();
            contexto.DesbloquearSiguienteNivel(numeroNivel);
            escenaResultado = new PantallaVictoria(numeroNivel);
        }
    }

    // Dibuja el mundo y el jugador utilizando las coordenadas de la cámara.
    public virtual void Render()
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

        poolProyectiles.Render();
        Raylib.EndMode2D();
        if (!laboratorio)
            Raylib.DrawText($"Nivel {numeroNivel}", 25, 25, 32, Color.White);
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

    public bool IntentarDisparar(float x, float y, float velocidadX, float velocidadY, bool aliado)
    {
        return poolProyectiles.IntentarObtener(x, y, velocidadX, velocidadY, aliado);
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
