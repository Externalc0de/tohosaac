using System.Numerics;
using System.Runtime.InteropServices;
using Raylib_cs;

namespace tboisaac;

public class Program
{
    static void Main(string[] args)
    {
        const int canvasWidth = 1920;
        const int canvasHeight = 1080;

        Raylib.SetConfigFlags(ConfigFlags.VSyncHint | ConfigFlags.ResizableWindow);
        Raylib.InitWindow(1280, 720, "tboisaac");
        Raylib.SetWindowMinSize(426, 240);

        RenderTexture2D canvas = Raylib.LoadRenderTexture(canvasWidth, canvasHeight);
        
        Raylib.SetTextureFilter(canvas.Texture, TextureFilter.Point);

        Player player = new Player();
        player.posX = (canvasWidth / 2) - (player.defaultSize.X / 2);
        player.posY = (canvasHeight / 2) - (player.defaultSize.Y / 2);

        var (playerHitbox, playerSprite) = player.setupPlayer();

        Rectangle bobstacle = new Rectangle();
        bobstacle.Size = new Vector2(200, 200);
        bobstacle.Position = new Vector2((canvasWidth / 2) - 100, (canvasHeight / 2) + 400);

        Texture2D sprite = Raylib.LoadTexture("resources/textures/okuuravenwings.png");

        while (!Raylib.WindowShouldClose())
        {
            float deltaTime = Raylib.GetFrameTime();

            Raylib.BeginTextureMode(canvas);
            Raylib.ClearBackground(Color.SkyBlue);

            Raylib.DrawRectangleRec(bobstacle, Color.Maroon);

            Rectangle source = new Rectangle();
            source.Size = new Vector2((float)sprite.Width, (float)sprite.Height);
            source.Position = Vector2.Zero;

            Rectangle dest = new Rectangle();
            dest.Size = new Vector2(125, 150);
            dest.Position = new Vector2(
                playerHitbox.Position.X + (playerHitbox.Width - dest.Width) / 2f,
                playerHitbox.Position.Y + (playerHitbox.Height - dest.Height) / 2f
            );

            Vector2 origin = Vector2.Zero;

            Raylib.DrawTexturePro(sprite, source, dest, origin, 0.0f, Color.White);
            Raylib.DrawRectangleRec(playerHitbox, Raylib.Fade(Color.Blue, 0.5f));

            Raylib.EndTextureMode();

            player.currentSpeed = player.defaultSpeed * player.speedMult;
            player.currentDamage = player.defaultDamage * player.damageMult;
            player.currentTears = player.defaultTears * player.tearsMult;

            player.currentSize.X = player.defaultSize.X * player.sizeMult;
            player.currentSize.Y = player.defaultSize.Y * player.sizeMult;

            float screenWidth = Raylib.GetScreenWidth();
            float screenHeight = Raylib.GetScreenHeight();

            float scale = MathF.Min(screenWidth / canvasWidth, screenHeight / canvasHeight);

            float scaledWidth = canvasWidth * scale;
            float scaledHeight = canvasHeight * scale;
            float offsetX = (screenWidth - scaledWidth) * 0.5f;
            float offsetY = (screenHeight - scaledHeight) * 0.5f;

            Rectangle sourceRec = new Rectangle(0, 0, canvasWidth, -canvasHeight);
            Rectangle destRec = new Rectangle(offsetX, offsetY, scaledWidth, scaledHeight);

            Raylib.BeginDrawing();

                Raylib.ClearBackground(Color.Black);
                Raylib.DrawTexturePro(canvas.Texture, sourceRec, destRec, Vector2.Zero, 0.0f, Color.White);

            Raylib.EndDrawing();
        }

        Raylib.UnloadRenderTexture(canvas);
        Raylib.CloseWindow();
    }
}