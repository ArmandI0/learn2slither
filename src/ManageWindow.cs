using Raylib_cs;

namespace Learn2Slither.src
{
    class ManageWindow
    {
        public const int gridSize = 10;
        public const int cellSize = 60;
        public const int windowsSize = gridSize * cellSize;
        private const string title = "Learn2Slither";

        public void Init()
        {
            Raylib.InitWindow(windowsSize, windowsSize, title);
            Raylib.SetTargetFPS(60);
        }

        public static void DrawMap()
        {
            for (int y = 0; y < gridSize; y++)
            {
                for (int x = 0; x < gridSize; x++)
                {
                    Color color = (x + y) % 2 == 0 ? Color.White : Color.RayWhite;
                    Raylib.DrawRectangle(
                        x * cellSize,
                        y * cellSize,
                        cellSize,
                        cellSize,
                        color
                    );
                }
            }
        }
        
    }
    
}
