// Enemigo que dispara: conserva su temporizador y delega la creación del ataque.
public class ShooterEnemy : Enemy
{
    private readonly float shootSpeed;
    private readonly float bulletSpeedX;
    private readonly float bulletSpeedY;
    private float timer;
    private readonly EscenaNivel nivel;

    public ShooterEnemy(float x, float y, float sS, float shX, float shY,
        EscenaNivel niv) : base(x, y)
    {
        EstablecerVelocidad(0.0f, 0.0f);
        shootSpeed = sS;
        bulletSpeedX = shX;
        bulletSpeedY = shY;
        nivel = niv;
    }

    public override void Update(float fixedTimeStep, List<Tile> groundTiles,
        List<Tile> wallTiles, Player player)
    {
        commonUpdate(groundTiles, player);
        if (!GetAlive()) return;

        timer += fixedTimeStep;
        if (timer > shootSpeed)
        {
            timer = 0.0f;
            Disparar(nivel, bulletSpeedX, bulletSpeedY);
        }
    }
}
