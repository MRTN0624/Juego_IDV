// Enemigo saltarín: salta cuando está apoyado y vuelve a hacerlo al aterrizar.
public class JumpingEnemy : Enemy
{
    private readonly float jumpSpeed;

    public JumpingEnemy(float x, float y, float sX, float sY) : base(x, y)
    {
        EstablecerVelocidad(sX, 0.0f);
        jumpSpeed = sY;
    }

    public override void Update(float fixedTimeStep, List<Tile> groundTiles,
        List<Tile> wallTiles, Player player)
    {
        commonUpdate(groundTiles, player);
        if (!GetAlive()) return;

        if (EstaEnSuelo())
            Saltar(jumpSpeed);

        MoverHorizontalmente(fixedTimeStep, wallTiles);
        AplicarGravedad(fixedTimeStep);
        MoverVerticalmente(fixedTimeStep, groundTiles);
    }
}
