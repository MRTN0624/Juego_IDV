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
    public void MoverHorizontalmente(
        float fixedTimeStep,
        int direccion,
        List<Tile> wallTiles,
        float anchoMundo)
    {
        float destino = X + direccion * HorizontalSpeed * fixedTimeStep;

        // Evitar salir de los límites del mundo.
        destino = Math.Clamp(destino, 0.0f, anchoMundo - Size);

        foreach (Tile tile in wallTiles)
        {
            float paredIzquierda = tile.GetX();
            float paredDerecha = tile.GetX() + tile.GetSize();

            // Comprobar que el jugador está a la altura de la pared.
            bool solapaVerticalmente =
                Y + Size > tile.GetY() &&
                Y < tile.GetY() + tile.GetSize();

            if (!solapaVerticalmente)
                continue;

            // Movimiento hacia la derecha.
            if (direccion > 0 &&
                X + Size <= paredIzquierda &&
                destino + Size >= paredIzquierda)
            {
                destino = paredIzquierda - Size;
            }

            // Movimiento hacia la izquierda.
            else if (direccion < 0 &&
                     X >= paredDerecha &&
                     destino <= paredDerecha)
            {
                destino = paredDerecha;
            }

            // Evitar permanecer dentro de una pared.
            else if (destino < paredDerecha &&
                     destino + Size > paredIzquierda &&
                     Y + Size > tile.GetY() &&
                     Y < tile.GetY() + tile.GetSize())
            {
                if (direccion > 0)
                    destino = paredIzquierda - Size;
                else if (direccion < 0)
                    destino = paredDerecha;
            }
        }

        X = Math.Clamp(destino, 0.0f, anchoMundo - Size);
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

    public void MoverVerticalmente(
        float fixedTimeStep,
        List<Tile> groundTiles)
    {
        float previousY = Y;
        float destinoY = Y + VerticalSpeed * fixedTimeStep;

        float mejorSuperficie = VerticalSpeed >= 0
            ? float.PositiveInfinity
            : float.NegativeInfinity;

        bool colision = false;

        foreach (Tile tile in groundTiles)
        {
            float tileX = tile.GetX();
            float tileY = tile.GetY();
            float tileSize = tile.GetSize();

            // Comprobar colisión horizontal.
            bool horizontal =
                X + Size > tileX &&
                X < tileX + tileSize;

            if (!horizontal)
                continue;

            if (VerticalSpeed >= 0)
            {
                // Caída sobre el tile.
                bool cruzando =
                    previousY + Size <= tileY &&
                    destinoY + Size >= tileY;

                // También contempla pequeños solapamientos.
                bool solapando =
                    previousY + Size > tileY &&
                    previousY < tileY + tileSize;

                if ((cruzando || solapando) &&
                    tileY < mejorSuperficie)
                {
                    mejorSuperficie = tileY;
                    colision = true;
                }
            }
            else
            {
                // Golpe contra la parte inferior del tile.
                float parteInferior = tileY + tileSize;

                bool cruzando =
                    previousY >= parteInferior &&
                    destinoY <= parteInferior;

                bool solapando =
                    previousY < parteInferior &&
                    previousY + Size > tileY;

                if ((cruzando || solapando) &&
                    parteInferior > mejorSuperficie)
                {
                    mejorSuperficie = parteInferior;
                    colision = true;
                }
            }
        }

        if (colision)
        {
            if (VerticalSpeed >= 0)
            {
                Y = mejorSuperficie - Size;
                IsGrounded = true;
            }
            else
            {
                Y = mejorSuperficie;
                IsGrounded = false;
            }

            VerticalSpeed = 0;
        }
        else
        {
            Y = destinoY;
            IsGrounded = false;
        }
    }


    // Aterrizaje de los enemigos en los tiles de suelo.
    public void MoverVerticalmenteAterrizaje(float fixedTimeStep, List<Tile> groundTiles)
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
