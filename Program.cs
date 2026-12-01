using Learn2Slither.src;
using Raylib_cs;
namespace Learn2Slither
{
    class Program
    {
        static void Main(string[] args)
        {
            bool gameOver = false;
            var window = new ManageWindow();
            var game = new Game();
            var interpreter = new Interpreter();
            var agent = new Agent();
            var metrics = new TrainingMetrics();

            bool stepByStep = false;    // Démarre en défilement continu
            float moveTimer = 0f;
            float moveInterval = 0.10f; // 10 coups/seconde en mode continu
            while (!Raylib.WindowShouldClose())
            {
                // Bascule entre mode continu et mode pas à pas
                if (Raylib.IsKeyPressed(KeyboardKey.Space))
                {
                    stepByStep = !stepByStep;
                    moveTimer = 0f;
                }

                // Détermine si on exécute un pas sur cette frame
                bool shouldStep = false;

                if (stepByStep)
                {
                    // Mode pas à pas : flèche droite pour avancer d'un coup
                    if (Raylib.IsKeyPressed(KeyboardKey.Right))
                        shouldStep = true;
                }
                else
                {
                    // Mode continu : avance automatiquement selon moveInterval
                    moveTimer += Raylib.GetFrameTime();
                    if (moveTimer >= moveInterval)
                    {
                        shouldStep = true;
                        moveTimer = 0f;
                    }
                }

                if (shouldStep)
                {
                    int boardState = interpreter.GetState(game);
                    Direction action = agent.getAction(boardState);

                    GameStatus status = game.ManageGame(action);
                    double reward = interpreter.GetReward(status);
                    bool isDone = (status == GameStatus.GameOver);
                    int nextState = interpreter.GetState(game);

                    agent.Update(boardState, action, reward, nextState, isDone);

                    metrics.LastAction = action.ToString();
                    metrics.CurrentLength = game.snake.Body.Count;
                    if (metrics.CurrentLength > metrics.MaxLength)
                        metrics.MaxLength = metrics.CurrentLength;

                    if (isDone)
                    {
                        metrics.Episode++;
                        game = new Game();
                    }
                }

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.White);

                window.DrawMap(game.map, game.snake);
                window.DrawMetrics(metrics);

                Raylib.EndDrawing();
            }
        }
    }
}