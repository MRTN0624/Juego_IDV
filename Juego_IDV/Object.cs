using Raylib_cs;

public class Object
{
    // Posición horizontal del jugador
    private float objectX;

    // Posición vertical del jugador
    private float objectY;

    // Tamaño del personaje
    public const int ObjectSize = 50;

    // Altura del suelo en coordenadas de pantalla
    public const float GroundY = 3720.0f;
    
    // Constructor -> Inicializa el objeto
    public Object(float x, float y)
    {
        objectX = x;
        objectY = y;
    }
    // Render() -> Dibuja al jugador
    public void Render()
    {
        // Dibuja al personaje como un cuadrado azul
        Raylib.DrawRectangle(
            (int)objectX,
            (int)objectY,
            ObjectSize,
            ObjectSize,
            Color.Green
        );
    }

    public float GetX()
    {
        return objectX;
    }

    public float GetY()
    {
        return objectY;
    }
}