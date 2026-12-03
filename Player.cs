using System.Numerics;
using Raylib_cs;

public class Player : Entity
{
    public float currentTears = 1;

    public float defaultTears = 1;

    public float tearsMult = 1;

    public string[] powerups = {};

    public override Texture2D createSprite()
    { 
        return Raylib.LoadTexture("resources/textures/okuuravenwings.png");
    }
}
