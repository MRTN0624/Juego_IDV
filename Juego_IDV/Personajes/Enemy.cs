using Raylib_cs;

// Subclass Sandbox: las subclases combinan operaciones, que ahora delegan
// los cálculos físicos y visuales en los componentes.
public abstract class Enemy : Character
{
    protected Enemy(float x, float y) : base(x, y, 200.0f, 0.0f, 50, true, 50)
    {
        EstablecerRenderComponent(new RectangleRenderComponent(
            () => new Rectangle(fisicas.X, fisicas.Y, fisicas.Size, fisicas.Size),
            () => Color.DarkBlue));
    }

    public abstract void Update(float fixedTimeStep, List<Tile> groundTiles,
        List<Tile> wallTiles);

    protected void commonUpdate(List<Tile> groundTiles)
    {
        base.Update(groundTiles);
        if (!GetAlive()) return;

        if (collisionWithPlayer())
        {
            int direccion = fisicas.X > Player.GetInstance().GetX() ? -1 : 1;
            Player.GetInstance().RecibirDanho(direccion, 5);
        }
    }

    // Se conserva el contrato protegido del sandbox.
    protected bool EstaEnSuelo() => fisicas.IsGrounded;

    protected void EstablecerVelocidad(float velocidadX, float velocidadY)
    {
        fisicas.EstablecerVelocidad(velocidadX, velocidadY);
    }

    protected void MoverHorizontalmente(float fixedTimeStep, List<Tile> wallTiles)
    {
        fisicas.MoverHorizontalmenteConRebote(fixedTimeStep, wallTiles, GameLoop.WorldWidth);
    }

    protected void MoverVerticalmente(float fixedTimeStep, List<Tile> groundTiles)
    {
        fisicas.MoverVerticalmenteAterrizaje(fixedTimeStep, groundTiles);
    }

    protected void AplicarGravedad(float fixedTimeStep)
    {
        fisicas.AplicarGravedad(fixedTimeStep);
    }

    protected void Saltar(float impulso)
    {
        fisicas.Saltar(impulso);
    }

    // Crear y disparar un ataque sigue siendo comportamiento del enemigo.
    protected void Disparar(EscenaNivel nivel, float velocidadX, float velocidadY)
    {
        float origenX = velocidadX < 0.0f
            ? fisicas.X - (fisicas.Size - 30)
            : fisicas.X + fisicas.Size;

        nivel.IntentarDisparar(origenX, fisicas.Y, velocidadX, velocidadY, false);
    }

    protected bool collisionWithPlayer()
    {
        return fisicas.IntersecaRectangulo(Player.GetInstance().GetX(), Player.GetInstance().GetY(),
            Player.GetInstance().GetSize(), Player.GetInstance().GetSize());
    }

    protected bool collisionWithTiles(Tile tile)
    {
        return fisicas.IntersecaRectangulo(tile.GetX(), tile.GetY(),
            tile.GetSize(), tile.GetSize());
    }
}
