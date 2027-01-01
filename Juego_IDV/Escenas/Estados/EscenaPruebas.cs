using Raylib_cs;

// Laboratorio independiente: reutiliza la simulación real de EscenaNivel.
public sealed class EscenaPruebas : EscenaNivel
{
    public EscenaPruebas() : base(1, true) { }

    public override void ReadInput(ContextoEscena contexto)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.B))
        {
            contexto.CambiarEstado(new MenuInicial());
            return;
        }
        if (Raylib.IsKeyPressed(KeyboardKey.R))
        {
            contexto.CambiarEstado(new EscenaPruebas());
            return;
        }
        if (Raylib.IsKeyPressed(KeyboardKey.L))
        {
            enemies.Clear();
            objects.Clear();
            ataques.Clear();
            poolProyectiles.LiberarTodos();
        }
        if (Player.GetInstance().GetAlive())
        {
            if (Raylib.IsKeyPressed(KeyboardKey.One)) CrearEnemigo(1);
            if (Raylib.IsKeyPressed(KeyboardKey.Two)) CrearEnemigo(2);
            if (Raylib.IsKeyPressed(KeyboardKey.Three)) CrearEnemigo(3);
            if (Raylib.IsKeyPressed(KeyboardKey.Four)) CrearEnemigo(4);
            if (Raylib.IsKeyPressed(KeyboardKey.Five)) CrearObjeto(1);
            if (Raylib.IsKeyPressed(KeyboardKey.Six)) CrearObjeto(2);
            if (Raylib.IsKeyPressed(KeyboardKey.Seven)) CrearObjeto(3);
            if (Raylib.IsKeyPressed(KeyboardKey.Eight)) CrearObjeto(0);
        }
        base.ReadInput(contexto);
    }

    private float PosicionCercana(float distancia)
    {
        float x = Player.GetInstance().GetX();
        return x + distancia <= GameLoop.WorldWidth - 50
            ? x + distancia : Math.Max(0, x - distancia);
    }

    private void CrearEnemigo(int tipo)
    {
        float x = PosicionCercana(250 + (enemies.Count % 3) * 70);
        float y = Player.GroundY - 50;
        float direccion = x > Player.GetInstance().GetX() ? -1 : 1;
        switch (tipo)
        {
            case 1: enemies.Add(new BasicEnemy(x, y, direccion * 90)); break;
            case 2: enemies.Add(new FlyingEnemy(x, y - 180, direccion * 110, 0)); break;
            case 3: enemies.Add(new JumpingEnemy(x, y, direccion * 70, -650)); break;
            case 4: enemies.Add(new ShooterEnemy(x, y, 1.5f, direccion * 220, 0, this)); break;
        }
    }

    private void CrearObjeto(int tipo)
    {
        objects.Add(new Object(PosicionCercana(95 + (objects.Count % 3) * 60),
            Player.GroundY - Object.ObjectSize, Player.GetInstance(), tipo));
    }

    public override void FixedUpdate(ContextoEscena contexto, double fixedTimeStep)
    {
        // La derrota congela las pruebas; R reinicia el laboratorio, no el nivel normal.
        if (Player.GetInstance().GetAlive())
            base.FixedUpdate(contexto, fixedTimeStep);
        ataques.RemoveAll(a => !a.GetActive() ||
            a.GetX() < -100 || a.GetX() > GameLoop.WorldWidth + 100 ||
            a.GetY() < 0 || a.GetY() > GameLoop.WorldHeight + 100);
    }

    // No existe puerta ni victoria en el laboratorio.
    protected override void ComprobarResultado(ContextoEscena contexto)
    {
        if (!Player.GetInstance().GetAlive())
            Player.GetInstance().MostrarDerrota();
    }

    public override void Render()
    {
        base.Render();
        Raylib.DrawRectangle(20, 20, 1040, 395, Color.DarkGray);
        Raylib.DrawText("LABORATORIO DE PRUEBAS", 40, 35, 40, Color.White);
        Raylib.DrawText("1 Basico   2 Volador   3 Saltarin   4 Tirador", 40, 95, 31, Color.White);
        Raylib.DrawText("5 Espada   6 Boomerang   7 Pistola   8 Vida", 40, 145, 31, Color.White);
        Raylib.DrawText("A/D Mover   ESPACIO Saltar   Q Atacar", 40, 195, 31, Color.White);
        Raylib.DrawText("L Limpiar   R Reiniciar   ESC Pausa   B Menu", 40, 245, 31, Color.White);
        Raylib.DrawText($"Enemigos activos: {enemies.Count(e => e.GetAlive())}   Objetos: {objects.Count(o => o.GetVisible())}", 40, 300, 30, Color.White);
        Raylib.DrawText($"Pool: {poolProyectiles.Activos}/{poolProyectiles.Capacidad}  Reusos: {poolProyectiles.Reutilizaciones}  Lleno: {poolProyectiles.Rechazados}", 40, 350, 29, Color.White);
        if (!Player.GetInstance().GetAlive())
            Raylib.DrawText("DERROTA - R para volver a probar", 80, 450, 44, Color.Red);
    }
}
