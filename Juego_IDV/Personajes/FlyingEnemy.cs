// Enemigo volador: utiliza movimiento libre sin aplicar gravedad.
public class FlyingEnemy : Enemy
{
    public FlyingEnemy(float x, float y, float sX, float sY) : base(x, y)
    {
        EstablecerVelocidad(sX, sY);
    }

    public override void Update(float fixedTimeStep, List<Tile> groundTiles,
        List<Tile> wallTiles, Player player)
    {
        commonUpdate(groundTiles, player);
        if (!GetAlive()) return;

        MoverHorizontalmente(fixedTimeStep, wallTiles);
        MoverVerticalmente(fixedTimeStep);
    }
}
