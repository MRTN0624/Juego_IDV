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
        // Configuración de plataformas
        if (!laboratorio && numeroNivel == 1)
        {
            exitDoor = new ExitDoor(240, 260, 60, 90);

            int[][] posiciones = {
                new[] { 180, 3560 },
                new[] { 400, 3400 },
                new[] { 650, 3240 },
                new[] { 400, 3080 },
                new[] { 180, 2920 },
                new[] { 400, 2760 },
                new[] { 650, 2600 },
                new[] { 400, 2440 },
                new[] { 180, 2280 },
                new[] { 400, 2120 },
                new[] { 650, 1960 },
                new[] { 400, 1800 },
                new[] { 180, 1640 },
                new[] { 400, 1480 },
                new[] { 650, 1320 },
                new[] { 400, 1160 },
                new[] { 400, 840 },
                new[] { 650, 680 },
                new[] { 400, 520 },
                new[] { 180, 360 }
};

            foreach (int[] posicion in posiciones)
            {
                for (int x = posicion[0]; x < posicion[0] + 180; x += 50)
                {
                    groundTiles.Add(new Tile(x, posicion[1]));
                }
            }
        }
        else if (!laboratorio)
        {
            int[] posiciones = numeroNivel switch
            {
                2 => new[] { 160, 350, 540, 730, 570, 410, 250, 90, 280, 470, 660, 500, 340, 180, 360, 540, 720, 560, 400, 240, 100 },
                3 => new[] { 180, 380, 580, 780, 580, 380, 180, 80, 280, 480, 680, 820, 620, 420, 220, 80, 280, 480, 680, 500, 300 },
                _ => throw new ArgumentOutOfRangeException(nameof(numeroNivel))
            };

            int anchoPlataforma = numeroNivel == 2 ? 160 : 140;

            for (int i = 0; i < posiciones.Length; i++)
            {
                int plataformaX = posiciones[i];
                int plataformaY = GroundY - (i + 1) * 160;

                for (int x = plataformaX; x < plataformaX + anchoPlataforma; x += 50)
                {
                    groundTiles.Add(new Tile(x, plataformaY));
                }
            }

            exitDoor = new ExitDoor(
                posiciones[^1] + (anchoPlataforma - 60) / 2,
                260,
                60,
                90
            );
        }

        // Suelo y techo
        for (int x = 0; x < GameLoop.WorldWidth; x += Tile.size)
        {
            groundTiles.Add(new Tile(x, GroundY));
            groundTiles.Add(new Tile(x, 0));
        }


        // Pared izquierda y derecha
        for (int y = 0; y < GameLoop.WorldHeight; y += Tile.size)
        {
            wallTiles.Add(new Tile(0, y));
            wallTiles.Add(new Tile(GameLoop.WorldWidth - Tile.size, y));
        }

        // Guardar dimensiones de pantalla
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
