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
        private const int panelWidth = 360;

        private readonly Texture2D[] _headTextures;
        private readonly Texture2D[] _neckTexture;
        private readonly Texture2D[] _neckTextureAngle;
        private readonly Texture2D[] _bodyTexture;
        private readonly Texture2D _background;


        public ManageWindow()
        {
            Raylib.InitWindow(windowsSize + panelWidth, windowsSize, title);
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
        
        public void DrawMetrics(TrainingMetrics m)
        {
            int startX = windowsSize;
            int padding = 20;
            int contentX = startX + padding;
            int contentWidth = panelWidth - (padding * 2);
            int y = 20;

            // 1. Fond du panneau latéral + bordure de séparation
            Raylib.DrawRectangle(startX, 0, panelWidth, windowsSize, new Color(28, 32, 38, 255));
            Raylib.DrawLine(startX, 0, startX, windowsSize, new Color(70, 80, 95, 255));

            // 2. En-tête et badge de mode
            Raylib.DrawText("Q-LEARNING HUD", contentX, y, 24, Color.White);
            y += 35;

            Color modeColor = m.IsTraining ? new Color(230, 140, 40, 255) : new Color(60, 190, 110, 255);
            string modeText = m.IsTraining ? "MODE: ENTRAINEMENT" : "MODE: EXPLOITATION";
            Raylib.DrawRectangle(contentX, y, contentWidth, 28, modeColor);
            Raylib.DrawText(modeText, contentX + 10, y + 6, 16, Color.Black);
            y += 45;

            // 3. Section Partie & Performances
            DrawSectionTitle("PERFORMANCES", contentX, ref y);
            DrawStatLine("Episode :", $"{m.Episode}", contentX, contentWidth, ref y, Color.White);
            DrawStatLine("Longueur :", $"{m.CurrentLength}  (Max: {m.MaxLength})", contentX, contentWidth, ref y, new Color(110, 230, 140, 255));
            DrawStatLine("Durée :", $"{m.CurrentDuration}  (Max: {m.MaxDuration})", contentX, contentWidth, ref y, Color.White);
            DrawStatLine("Pommes Vertes :", $"{m.GreenApples}", contentX, contentWidth, ref y, Color.Green);
            DrawStatLine("Pommes Rouges :", $"{m.RedApples}", contentX, contentWidth, ref y, Color.Red);
            y += 15;

            // 4. Section Paramètres RL + barre visuelle pour Epsilon
            DrawSectionTitle("AGENT & HYPERPARAMETRES", contentX, ref y);
            DrawStatLine("Epsilon :", $"{m.Epsilon:P1}", contentX, contentWidth, ref y, Color.Gold);

            // Jauge d'exploration (Epsilon)
            Raylib.DrawRectangle(contentX, y, contentWidth, 12, new Color(50, 55, 65, 255));
            Raylib.DrawRectangle(contentX, y, (int)(contentWidth * Math.Clamp(m.Epsilon, 0, 1)), 12, Color.Gold);
            y += 28;

            // 5. Section Décision en direct & Q-Values
            DrawSectionTitle("DECISION EN COURS", contentX, ref y);
            string decisionType = m.WasExploration ? "Exploration (Hasard)" : "Exploitation (Q-Max)";
            Color decisionColor = m.WasExploration ? Color.Orange : Color.Green;
            DrawStatLine("Action :", $"{m.LastAction}", contentX, contentWidth, ref y, Color.White);
            DrawStatLine("Type :", decisionType, contentX, contentWidth, ref y, decisionColor);
            y += 10;

            // Affichage des 4 valeurs Q de l'état courant
            DrawQValueBar("UP", m.QUp, m.CurrentAction == Direction.Up, contentX, contentWidth, ref y);
            DrawQValueBar("DOWN", m.QDown, m.CurrentAction == Direction.Down, contentX, contentWidth, ref y);
            DrawQValueBar("LEFT", m.QLeft, m.CurrentAction == Direction.Left, contentX, contentWidth, ref y);
            DrawQValueBar("RIGHT", m.QRight, m.CurrentAction == Direction.Right, contentX, contentWidth, ref y);

            // 6. Pied de panneau : Raccourcis clavier utiles
            int footerY = windowsSize - 75;
            Raylib.DrawLine(contentX, footerY - 10, contentX + contentWidth, footerY - 10, new Color(60, 65, 75, 255));
            Raylib.DrawText($"FPS Cible: {m.TargetFps} (Fleches Haut/Bas)", contentX, footerY, 15, Color.Gray);
            Raylib.DrawText("[ESPACE] Pause   [T] Toggle Train", contentX, footerY + 22, 15, Color.Gray);
        }

        // --- Méthodes utilitaires privées pour garder DrawMetrics lisible ---

        private static void DrawSectionTitle(string title, int x, ref int y)
        {
            Raylib.DrawText(title, x, y, 16, new Color(140, 160, 190, 255));
            y += 22;
            Raylib.DrawLine(x, y - 4, x + panelWidth - 40, y - 4, new Color(60, 70, 85, 255));
            y += 6;
        }

        private static void DrawStatLine(string label, string value, int x, int width, ref int y, Color valueColor)
        {
            Raylib.DrawText(label, x, y, 18, Color.LightGray);
            int valWidth = Raylib.MeasureText(value, 18);
            Raylib.DrawText(value, x + width - valWidth, y, 18, valueColor);
            y += 26;
        }

        private static void DrawQValueBar(string dir, double qVal, bool isCurrentAction, int x, int width, ref int y)
        {
            Color valColor = isCurrentAction
                ? Color.Gold
                : qVal > 0 ? Color.Green : (qVal < 0 ? Color.Red : Color.Gray);
            string text = $"{qVal:+0.00;-0.00;0.00}";

            Raylib.DrawText(isCurrentAction ? $"> {dir}" : dir, x, y, 16,
                isCurrentAction ? Color.Gold : Color.LightGray);
            int valWidth = Raylib.MeasureText(text, 16);
            Raylib.DrawText(text, x + width - valWidth, y, 16, valColor);
            y += 22;
        }
    }

    public class TrainingMetrics
    {
        // Progression de l'entraînement
        public int Episode { get; set; }
        public int CurrentLength { get; set; }
        public int MaxLength { get; set; }
        public int CurrentDuration { get; set; }
        public int MaxDuration { get; set; }
        public int GreenApples { get; set; }
        public int RedApples { get; set; }

        // Hyperparamètres Q-Learning
        public double Epsilon { get; set; }
        public double Alpha { get; set; }
        public double Gamma { get; set; }
        public int KnownStatesCount { get; set; }

        // Décision en temps réel (optionnel mais très utile pour déboguer)
        public string LastAction { get; set; } = "-";
        public bool WasExploration { get; set; }
        public double QUp { get; set; }
        public double QDown { get; set; }
        public double QLeft { get; set; }
        public double QRight { get; set; }
        public Direction? CurrentAction { get; set; }

        // Mode & vitesse
        public int TargetFps { get; set; } = 60;
        public bool IsTraining { get; set; } = true;
    }
}
