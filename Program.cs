using Learn2Slither.src;
using Raylib_cs;
namespace Learn2Slither
{
    class Program
    {
        static void Main(string[] args)
        {
            var windows = new ManageWindow();
            windows.Init();

            while (!Raylib.WindowShouldClose())
            {
                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.White);

                ManageWindow.DrawMap();

                Raylib.EndDrawing();
            }
        }
    }
}