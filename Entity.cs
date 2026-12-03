using System.Numerics;
using Raylib_cs;

public class Entity()
{
    public float posX = 0;
    public float posY = 0;

    public float velocityX = 0;
    public float velocityY = 0;

    public float acceleration = 600;
    public float deceleration = 600;

    public float health = 6;

    public float currentSpeed = 300;
    public float currentDamage = 1;
    public Vector2 currentSize = new Vector2(100, 150);

    public float defaultSpeed = 300;
    public float defaultDamage = 1;
    public Vector2 defaultSize = new Vector2(100, 150);

    public float speedMult = 1;
    public float damageMult = 1;
    public float sizeMult = 1;

    public virtual Texture2D createSprite()
    { 
        return Raylib.LoadTexture("resources/textures/okuuravenwings.png");
    }

    public virtual Rectangle createHitbox()
    {
        Rectangle playerHitbox = new Rectangle();
        playerHitbox.Position = new Vector2(posX, posY);
        playerHitbox.Size = currentSize;



        return playerHitbox;
    }
}