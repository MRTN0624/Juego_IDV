// Enemigo terrestre: combina movimiento horizontal, gravedad y aterrizaje.
public class BasicEnemy : Enemy
{
    public BasicEnemy(float x, float y, float sX) : base(x, y)
    {
        EstablecerVelocidad(sX, 0.0f);
    }

    public override void Update(float fixedTimeStep, List<Tile> groundTiles,
        List<Tile> wallTiles, Player player)
    {
        commonUpdate(groundTiles, player);
        if (!GetAlive()) return;

        if (EstaEnSuelo())
            MoverHorizontalmente(fixedTimeStep, wallTiles);

        AplicarGravedad(fixedTimeStep);
        MoverVerticalmente(fixedTimeStep, groundTiles);
    }
}
