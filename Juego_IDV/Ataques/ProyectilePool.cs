// Object Pool: reserva fija de proyectiles reutilizables para una partida.
// El jugador y los enemigos comparten la misma reserva.
public sealed class ProyectilePool
{
    private readonly Proyectile[] proyectiles;
    private readonly bool[] utilizados;
    public int Capacidad => proyectiles.Length;
    public int Reutilizaciones { get; private set; }
    public int Rechazados { get; private set; }

    public int Activos
    {
        get
        {
            int activos = 0;
            foreach (Proyectile proyectil in proyectiles)
                if (proyectil.GetActive()) activos++;
            return activos;
        }
    }

    public ProyectilePool(int capacidad)
    {
        if (capacidad <= 0) throw new ArgumentOutOfRangeException(nameof(capacidad));
        proyectiles = new Proyectile[capacidad];
        utilizados = new bool[capacidad];
        for (int i = 0; i < capacidad; i++)
            proyectiles[i] = new Proyectile();
    }

    // Si la reserva está llena, no se crea una instancia adicional.
    public bool IntentarObtener(float x, float y, float velocidadX, float velocidadY, bool aliado)
    {
        for (int i = 0; i < proyectiles.Length; i++)
        {
            Proyectile proyectil = proyectiles[i];
            if (proyectil.GetActive()) continue;
            if (utilizados[i]) Reutilizaciones++;
            utilizados[i] = true;
            proyectil.Reactivar(x, y, velocidadX, velocidadY, aliado);
            return true;
        }

        Rechazados++;
        return false;
    }

    public void Update(float fixedTimeStep, Player jugador, List<Enemy> enemigos, List<Tile> tiles)
    {
        foreach (Proyectile proyectil in proyectiles)
            if (proyectil.GetActive())
                proyectil.Update(fixedTimeStep, jugador, enemigos, tiles);
    }

    public void Render()
    {
        foreach (Proyectile proyectil in proyectiles)
            if (proyectil.GetActive()) proyectil.Render();
    }

    public void LiberarTodos()
    {
        foreach (Proyectile proyectil in proyectiles)
            proyectil.Desactivar();
    }
}
