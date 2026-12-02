using System.Numerics;

public class Player
{
    public float posX = 0;
    public float posY = 0;
    public float health = 6;

    public float currentSpeed = 300;
    public float currentDamage = 1;
    public float currentTears = 1;
    public Vector2 currentSize = new Vector2(100, 150);

    public float defaultSpeed = 300;
    public float defaultDamage = 1;
    public float defaultTears = 1;
    public Vector2 defaultSize = new Vector2(100, 150);

    public float speedMult = 1;
    public float damageMult = 1;
    public float tearsMult = 1;
    public float sizeMult = 1;

    public string[] powerups = {};
}
