using Raylib_cs;

// Representa la geometría del nivel, sus plataformas y la puerta de salida.
public class Level
{
    // Colección de plataformas
    private List<Platform> platforms = new List<Platform>();

    // Colección de tiles del suelo
    private List<Tile> groundTiles = new List<Tile>();

    // Colección de tiles de la pared
    private List<Tile> wallTiles = new List<Tile>();

    // Instancia de puerta de salida
    private ExitDoor? exitDoor; 

    // Posición del suelo
    private const int GroundY = 3720;

    // Ancho de pantalla
    private int screenWidth;

    // Alto de pantalla
    private int screenHeight;

    // Construye el escenario con las dimensiones del mundo.
    public Level(int screenWidth, int screenHeight, bool laboratorio = false, int numeroNivel = 1)
    {
        if (!laboratorio && numeroNivel == 1)
        {
            exitDoor = new ExitDoor(240, 260, 60, 90);

            // Elaborar lista de plataformas
            platforms.Add(new Platform(180, 3560, 180, 20));
            platforms.Add(new Platform(400, 3400, 180, 20));
            platforms.Add(new Platform(650, 3240, 180, 20));
            platforms.Add(new Platform(400, 3080, 180, 20));
            platforms.Add(new Platform(180, 2920, 180, 20));
            platforms.Add(new Platform(400, 2760, 180, 20));
            platforms.Add(new Platform(650, 2600, 180, 20));
            platforms.Add(new Platform(400, 2440, 180, 20));
            platforms.Add(new Platform(180, 2280, 180, 20));

            // Plataformas adicionales para ampliar el recorrido vertical
            platforms.Add(new Platform(400, 2120, 180, 20));
            platforms.Add(new Platform(650, 1960, 180, 20));
            platforms.Add(new Platform(400, 1800, 180, 20));
            platforms.Add(new Platform(180, 1640, 180, 20));
            platforms.Add(new Platform(400, 1480, 180, 20));
            platforms.Add(new Platform(650, 1320, 180, 20));
            platforms.Add(new Platform(400, 1160, 180, 20));
            platforms.Add(new Platform(180, 1000, 180, 20));
            platforms.Add(new Platform(400, 840, 180, 20));
            platforms.Add(new Platform(650, 680, 180, 20));
            platforms.Add(new Platform(400, 520, 180, 20));
            platforms.Add(new Platform(180, 360, 180, 20));

        }

        else if (!laboratorio)
        {
            // Recorridos provisionales: geometrías diferentes con el mismo sistema físico.
            int[] posiciones = numeroNivel switch
            {
                2 => new[] { 160, 350, 540, 730, 570, 410, 250, 90, 280, 470, 660, 500, 340, 180, 360, 540, 720, 560, 400, 240, 100 },
                3 => new[] { 180, 380, 580, 780, 580, 380, 180, 80, 280, 480, 680, 820, 620, 420, 220, 80, 280, 480, 680, 500, 300 },
                _ => throw new ArgumentOutOfRangeException(nameof(numeroNivel))
            };
            int anchoPlataforma = numeroNivel == 2 ? 160 : 140;
            for (int i = 0; i < posiciones.Length; i++)
                platforms.Add(new Platform(posiciones[i], GroundY - (i + 1) * 160, anchoPlataforma, 20));

            exitDoor = new ExitDoor(posiciones[^1] + (anchoPlataforma - 60) / 2, 260, 60, 90);
        }

        // Genera los tiles a lo largo de la superficie del suelo.
        const int tileSize = 50;

        for (int x = 0; x < screenWidth; x += tileSize)
        {
            // Evita que el último tile sobrepase los límites del nivel.
            int tileX = Math.Min(x, screenWidth - tileSize);

            groundTiles.Add(new Tile(tileX, GroundY));
        }

        this.screenWidth = screenWidth;
        this.screenHeight = screenHeight;
    }

    public void Render()
    {
        // Dibuja el suelo
        Raylib.DrawRectangle(
            0,          // Posición X
            GroundY,    // Posición Y
            screenWidth,  // Anchura
            screenHeight - GroundY, // Altura
            Color.Green // Color
        );

        // Dibuja todas las plataformas del nivel
        foreach (Platform platform in platforms)
        {
            platform.Render();
        }

        // Dibuja los tiles
        foreach (Tile tile in groundTiles)
        {
            tile.Render();
        }

        foreach (Tile tile in wallTiles)
        {
            tile.Render();
        }

        // Dibuja puerta de salida
        exitDoor?.Render();
    }

    // Devuelve la colección de plataformas del nivel
    public List<Platform> GetPlatforms()
    {
        return platforms;
    }


    public List<Tile> GetWallTiles()
    {
        return wallTiles;
    }

    public List<Tile> GetGroundTiles()
    {
        return groundTiles;
    }

    public List<Tile> GetAllTiles()
    {
        List<Tile> tiles = new List<Tile>(groundTiles);
        tiles.AddRange(wallTiles);
        return tiles;
    }

    // Comprueba si el jugador ha alcanzado la puerta de salida
    public bool CheckExit(Player player)
    {
        return exitDoor != null && exitDoor.CheckCollision(player);
    }
}
