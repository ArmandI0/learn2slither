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
            float moveInterval = 0.001f; // 10 coups/seconde en mode continu

            bool isTraining = true;

            if (args.Length > 0)
            {   
                string modelPath = args[0];
                if (agent.LoadQTable(modelPath))
                {
                    Console.WriteLine($"Modèle chargé : {modelPath}");
                    agent.SetEpsilon(0.0); // Exploitation pure
                    isTraining = false;    // Ne modifie pas la Q-table chargée
                }
                else
                {
                    Console.WriteLine($"Impossible de charger le modèle : {modelPath}");
                    return;
                }
            }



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

                bool isDone = false;
                if (shouldStep)
                {
                    int boardState = interpreter.GetState(game);
                    Direction action = agent.getAction(boardState);

                    GameStatus status = game.ManageGame(action);
                    double reward = interpreter.GetReward(status);
                    isDone = (status == GameStatus.GameOver || game.snake.Body.Count == 0);

                    // On évite GetState() si le serpent est mort ou vide : Update n'utilise pas nextState quand isDone == true
                    int nextState = isDone ? 0 : interpreter.GetState(game);

                    if (isTraining)
                    {
                        agent.Update(boardState, action, reward, nextState, isDone);
                    }

                    metrics.LastAction = action.ToString();
                    metrics.CurrentLength = game.snake.Body.Count;
                    if (metrics.CurrentLength > metrics.MaxLength)
                        metrics.MaxLength = metrics.CurrentLength;

                    if (isDone)
                    {
                        if (isTraining)
                            agent.UpdateEpsilon();

                        metrics.Epsilon = agent.epsilon;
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
            agent.ExportQTable("models/qtable.json");

        }
    }
}