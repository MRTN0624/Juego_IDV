// Un personaje posee un componente físico y hereda la composición visual.
public class Character : GameObject
{
    protected readonly PhysicsComponent fisicas;
    protected int life;
    protected bool alive;

    public Character(float x, float y, float speedX, float speedY, int size,
        bool gravityAffects, int vida)
    {
        fisicas = new PhysicsComponent(x, y, speedX, speedY, size, gravityAffects);
        life = vida;
        alive = true;
    }

    protected void Update(List<Tile> groundTiles)
    {
        if (life <= 0)
            alive = false;

        fisicas.ComprobarApoyo(groundTiles);
    }

    public float GetX() => fisicas.X;
    public float GetY() => fisicas.Y;
    public float GetSpeedX() => fisicas.HorizontalSpeed;
    public float GetSpeedY() => fisicas.VerticalSpeed;
    public int GetSize() => fisicas.Size;
    public bool GetAlive() => alive;

    public void lossLife(int danho)
    {
        life -= danho;
        Console.WriteLine(life.ToString());
    }
}
