using Raylib_cs;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
namespace Learn2Slither.src
{
    class ManageWindow
    {
        public const int gridSize = 10;
        public const int cellSize = 90;
        public const int windowsSize = gridSize * cellSize;
        private const string title = "Learn2Slither";

        private readonly Texture2D[] _headTextures;
        private readonly Texture2D[] _neckTexture;
        private readonly Texture2D[] _neckTextureAngle;
        private readonly Texture2D[] _bodyTexture;
        private readonly Texture2D _background;


        public ManageWindow()
        {
            Raylib.InitWindow(windowsSize, windowsSize, title);
            Raylib.SetTargetFPS(60);


            _headTextures = LoadRotatedTextures("assets/head.png");
            _neckTexture = LoadRotatedTextures("assets/neck.png");
            _neckTextureAngle = LoadRotatedTextures("assets/neck_90.png");
            _bodyTexture = LoadRotatedTextures("assets/body.png");
            _background = Raylib.LoadTexture("assets/grass.png");
        }

        private static Texture2D[] LoadRotatedTextures(string path)
        {
            Texture2D[] textures = new Texture2D[4];
            Image img = Raylib.LoadImage(path);

            for (int i = 0; i < 4; i++)
            {
                textures[i] = Raylib.LoadTextureFromImage(img);
                Raylib.ImageRotateCW(ref img); // Pivote de 90° dans la RAM pour l'itération suivante
            }

            Raylib.UnloadImage(img);
            return textures;
        }


        public void DrawMap(Map map, Snake snake)
        {
            Rectangle grassSource = new(0, 0, _background.Width, _background.Height);

            for (int y = 0; y < gridSize; y++)
            {
                for (int x = 0; x < gridSize; x++)
                {
                    Rectangle dest = new(x * cellSize, y * cellSize, cellSize, cellSize);
                    CellType type = map.GetCell(x, y);

                    if (type == CellType.GreenApple)
                    {
                        Raylib.DrawRectangleRec(dest, Color.Green);
                    }
                    else if (type == CellType.RedApple)
                    {
                        Raylib.DrawRectangleRec(dest, Color.Red);
                    }
                    else
                    {
                        // 1. Fond d'herbe sur chaque case (avec léger effet damier)
                        Color grassTint = (x + y) % 2 == 0 ? Color.White : new Color(230, 242, 230, 255);
                        Raylib.DrawTexturePro(_background, grassSource, dest, Vector2.Zero, 0f, grassTint);
                    }
                }
            }

            for (int i = 0; i < snake.Body.Count; i++)
            {
                Texture2D texture;
                if (i == 0)
                    texture = DrawHead(snake);
                else if (i == snake.Body.Count - 1)
                    texture = DrawBody(snake, i);
                else
                    texture = DrawNeck(snake, i);

                Position pos = snake.Body[i];
                Rectangle source = new(0, 0, texture.Width, texture.Height);
                Rectangle dest = new(pos.X * cellSize, pos.Y * cellSize, cellSize, cellSize);

                Raylib.DrawTexturePro(texture, source, dest, Vector2.Zero, 0f, Color.White);
            }
        }

        private Texture2D DrawHead(Snake snake)
        {
            if (snake.Body.Count() <= 1)
                return _headTextures[0];

            int xDir = snake.Body[0].X - snake.Body[1].X;
            int yDir = snake.Body[0].Y - snake.Body[1].Y;

            if (xDir != 0 && xDir > 0)
                return _headTextures[1];
            else if (xDir != 0 && xDir < 0)
                return _headTextures[3];
            else if (yDir > 0)
                return _headTextures[2];
            else
                return _headTextures[0];
        }

        private Texture2D DrawNeck(Snake snake, int index)
        {
            var current = snake.Body[index];
            var prev = snake.Body[index - 1];
            var next = snake.Body[index + 1];

            int prevX = prev.X - current.X;
            int prevY = prev.Y - current.Y;
            int nextX = next.X - current.X;
            int nextY = next.Y - current.Y;

            if (prevX == 0 && nextX == 0) return _neckTexture[0];
            if (prevY == 0 && nextY == 0) return _neckTexture[1];

            if ((prevY == -1 && nextX == 1) || (nextY == -1 && prevX == 1))
                return _neckTextureAngle[0];

            if ((prevY == 1 && nextX == 1) || (nextY == 1 && prevX == 1))
                return _neckTextureAngle[1];

            if ((prevY == 1 && nextX == -1) || (nextY == 1 && prevX == -1))
                return _neckTextureAngle[2];

            if ((prevY == -1 && nextX == -1) || (nextY == -1 && prevX == -1))
                return _neckTextureAngle[3];

            return _neckTexture[0];
        }

        private Texture2D DrawBody(Snake snake, int index)
        {
            int xDir = snake.Body[index - 1].X - snake.Body[index].X;
            int yDir = snake.Body[index - 1].Y - snake.Body[index].Y;

            if (xDir > 0) return _bodyTexture[1];
            if (xDir < 0) return _bodyTexture[3];
            if (yDir > 0) return _bodyTexture[2];
            
            return _bodyTexture[0];
        }

    }
    
}
