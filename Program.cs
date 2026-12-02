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

        while (!Raylib.WindowShouldClose())
        {
            float deltaTime = Raylib.GetFrameTime();

            Raylib.BeginTextureMode(canvas);
            Raylib.ClearBackground(Color.SkyBlue);

            Raylib.DrawRectangleV(new Vector2((canvasWidth / 2) - 100, (canvasHeight / 2) - 100), new Vector2(200, 200), Color.Red);
            Raylib.DrawRectangleV(new Vector2(player.posX, player.posY), player.currentSize * player.sizeMult, Raylib.Fade(Color.Blue, 0.5f));

            Raylib.EndTextureMode();

            if (Raylib.IsKeyDown(KeyboardKey.W)) { player.posY -= player.currentSpeed *  deltaTime; }
            if (Raylib.IsKeyDown(KeyboardKey.A)) { player.posX -= player.currentSpeed *  deltaTime; }
            if (Raylib.IsKeyDown(KeyboardKey.S)) { player.posY += player.currentSpeed *  deltaTime; }
            if (Raylib.IsKeyDown(KeyboardKey.D)) { player.posX += player.currentSpeed *  deltaTime; }

            player.currentSpeed = player.currentSpeed * player.speedMult;
            player.currentDamage = player.currentDamage * player.damageMult;
            player.currentTears = player.currentTears * player.tearsMult;

            player.currentSize.X = player.currentSize.X * player.sizeMult;
            player.currentSize.Y = player.currentSize.Y * player.sizeMult;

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