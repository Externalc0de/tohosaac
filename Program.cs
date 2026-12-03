using Raylib_cs;

namespace tboisaac;

public class Program
{
    static void Main(string[] args)
    {
        Raylib.SetConfigFlags(ConfigFlags.VSyncHint | ConfigFlags.ResizableWindow);
        Raylib.InitWindow(1280, 720, "tboisaac");
        Raylib.SetWindowMinSize(426, 240);

        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();

                Raylib.ClearBackground(Color.SkyBlue);

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}