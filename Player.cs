using System.Numerics;
using Raylib_cs;

public class Player : Entity
{
    public float currentTears = 1;

    public float defaultTears = 1;

    public float tearsMult = 1;

    public string[] powerups = {};

    public override (Rectangle, Rectangle) setupPlayer()
    {
        Rectangle playerHitbox = new Rectangle();
        playerHitbox.Position = new Vector2(posX, posY);
        playerHitbox.Size = currentSize;

        return (playerHitbox, playerHitbox);
    }
}
