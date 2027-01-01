// Componente físico de los personajes: almacena y modifica su estado físico.
// No conoce los controles, ataques, animaciones ni tipos de enemigo.
public sealed class PhysicsComponent
{
    private const float ToleranciaSuelo = 0.01f;

    public float X { get; private set; }
    public float Y { get; private set; }
    public float HorizontalSpeed { get; private set; }
    public float VerticalSpeed { get; private set; }
    public float Gravity { get; }
    public int Size { get; }
    public bool IsGrounded { get; private set; }

    public PhysicsComponent(float x, float y, float velocidadX, float velocidadY,
        int size, bool gravityAffects)
    {
        Size = size;
        Gravity = gravityAffects ? 900.0f : 0.0f;
        Reiniciar(x, y, velocidadX, velocidadY);
    }

    public void Reiniciar(float x, float y, float velocidadX, float velocidadY)
    {
        X = x;
        Y = y;
        EstablecerVelocidad(velocidadX, velocidadY);
        IsGrounded = false;
    }

    public void EstablecerVelocidad(float velocidadX, float velocidadY)
    {
        HorizontalSpeed = velocidadX;
        VerticalSpeed = velocidadY;
    }

    public void EstablecerVelocidadHorizontal(float velocidad)
    {
        HorizontalSpeed = velocidad;
    }

    public void InicializarApoyo(float suelo)
    {
        IsGrounded = Y + Size >= suelo;
    }

    public void ComprobarApoyo(List<Tile> groundTiles)
    {
        IsGrounded = false;
        foreach (Tile tile in groundTiles)
        {
            if (VerticalSpeed >= 0.0f && SolapaHorizontalmente(tile.GetX(), tile.GetSize()) &&
                Math.Abs(Y + Size - tile.GetY()) <= ToleranciaSuelo)
            {
                IsGrounded = true;
                break;
            }
        }
    }

    // Movimiento dirigido del jugador: el límite no invierte su dirección.
    public void MoverHorizontalmente(float fixedTimeStep, int direccion, float anchoMundo)
    {
        X = Math.Clamp(X + direccion * HorizontalSpeed * fixedTimeStep,
            0.0f, Math.Max(0.0f, anchoMundo - Size));
    }

    // Movimiento autónomo de enemigos: rebota en paredes y límites horizontales.
    public void MoverHorizontalmenteConRebote(float fixedTimeStep,
        List<Tile> wallTiles, float anchoMundo)
    {
        float destino = X + HorizontalSpeed * fixedTimeStep;
        float limite = Math.Max(0.0f, anchoMundo - Size);
        bool choque = false;

        if (HorizontalSpeed > 0.0f)
        {
            if (destino >= limite)
            {
                destino = limite;
                choque = true;
            }

            foreach (Tile tile in wallTiles)
            {
                float pared = tile.GetX() - Size;
                if (SolapaVerticalmente(tile.GetY(), tile.GetSize()) &&
                    X <= pared && destino >= pared)
                {
                    destino = pared;
                    choque = true;
                }
            }
        }
        else if (HorizontalSpeed < 0.0f)
        {
            if (destino <= 0.0f)
            {
                destino = 0.0f;
                choque = true;
            }

            foreach (Tile tile in wallTiles)
            {
                float pared = tile.GetX() + tile.GetSize();
                if (SolapaVerticalmente(tile.GetY(), tile.GetSize()) &&
                    X >= pared && destino <= pared)
                {
                    destino = pared;
                    choque = true;
                }
            }
        }

        X = Math.Clamp(destino, 0.0f, limite);
        if (choque) HorizontalSpeed = -HorizontalSpeed;
    }

    // Vuelo libre sin colisiones verticales (igual que antes de Component).
    public void MoverVerticalmente(float fixedTimeStep)
    {
        Y += VerticalSpeed * fixedTimeStep;
        IsGrounded = false;
    }

    // Aterrizaje de los enemigos en los tiles de suelo.
    public void MoverVerticalmente(float fixedTimeStep, List<Tile> groundTiles)
    {
        float destino = Y + VerticalSpeed * fixedTimeStep;
        float superficie = float.PositiveInfinity;

        if (VerticalSpeed >= 0.0f)
        {
            foreach (Tile tile in groundTiles)
            {
                float y = tile.GetY();
                if (SolapaHorizontalmente(tile.GetX(), tile.GetSize()) &&
                    Y + Size <= y + ToleranciaSuelo &&
                    destino + Size >= y && y < superficie)
                {
                    superficie = y;
                }
            }
        }

        if (!float.IsPositiveInfinity(superficie))
            Aterrizar(superficie);
        else
        {
            Y = destino;
            IsGrounded = false;
        }
    }

    // Aterrizaje del jugador: conserva el orden original de comprobación de plataformas.
    public void MoverVerticalmente(float fixedTimeStep, List<Platform> platforms, float suelo)
    {
        float previousY = Y;
        Y += VerticalSpeed * fixedTimeStep;
        IsGrounded = false;

        if (VerticalSpeed >= 0.0f)
        {
            foreach (Platform platform in platforms)
            {
                bool horizontalCollision = SolapaHorizontalmente(platform.GetX(), platform.GetWidth());
                bool verticalCollision = previousY + Size <= platform.GetY() &&
                    Y + Size >= platform.GetY();

                if (horizontalCollision && verticalCollision)
                {
                    Aterrizar(platform.GetY());
                    break;
                }
            }
        }

        if (VerticalSpeed >= 0.0f && Y + Size >= suelo)
            Aterrizar(suelo);
    }

    public void AplicarGravedad(float fixedTimeStep)
    {
        VerticalSpeed += Gravity * fixedTimeStep;
    }

    public void Saltar(float impulso)
    {
        if (!IsGrounded) return;
        VerticalSpeed = -Math.Abs(impulso);
        IsGrounded = false;
    }

    public bool IntersecaRectangulo(float x, float y, float width, float height)
    {
        return SolapaHorizontalmente(x, width) && SolapaVerticalmente(y, height);
    }

    private bool SolapaHorizontalmente(float x, float width)
    {
        return X + Size > x && X < x + width;
    }

    private bool SolapaVerticalmente(float y, float height)
    {
        return Y + Size > y && Y < y + height;
    }

    private void Aterrizar(float superficie)
    {
        Y = superficie - Size;
        VerticalSpeed = 0.0f;
        IsGrounded = true;
    }
}
