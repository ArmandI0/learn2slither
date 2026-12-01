using Learn2Slither.src;
using Raylib_cs;
namespace Learn2Slither
{
    class Program
    {
        static void Main(string[] args)
        {
            var window = new ManageWindow();
            var game = new Game();

            while (!Raylib.WindowShouldClose()|| game.GameOver() == GameStatus.GameOver)
            {
                if (Raylib.IsKeyPressed(KeyboardKey.Up))
                    game.ManageGame(Direction.Up);
                if (Raylib.IsKeyPressed(KeyboardKey.Right))
                    game.ManageGame(Direction.Right);
                if (Raylib.IsKeyPressed(KeyboardKey.Down))
                    game.ManageGame(Direction.Down);
                if (Raylib.IsKeyPressed(KeyboardKey.Left))
                    game.ManageGame(Direction.Left);

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.White);

                window.DrawMap(game.map, game.snake);

                Raylib.EndDrawing();
            }
        }
    }
}