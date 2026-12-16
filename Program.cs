using Learn2Slither.src;
using Raylib_cs;

namespace Learn2Slither
{
    class Program
    {
        private const int MaxSessionSteps = 10000;
        private const int MaxStepsWithoutGreenApple = 100;

        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                PrintUsage();
                return;
            }

            if (!TryParseArguments(args, out RunOptions options, out string? error))
            {
                if (!string.IsNullOrEmpty(error))
                    Console.WriteLine(error);
                PrintUsage();
                return;
            }

            var game = new Game();
            var interpreter = new Interpreter();
            var agent = new Agent();
            var metrics = new TrainingMetrics();

            if (!string.IsNullOrEmpty(options.LoadPath))
            {
                string modelPath = options.LoadPath;
                if (agent.LoadQTable(modelPath))
                {
                    Console.WriteLine($"Load trained model from {modelPath}");
                    agent.SetEpsilon(0.0);
                }
                else
                {
                    Console.WriteLine($"Unable to load model: {modelPath}");
                    return;
                }
            }

            bool isTraining = !options.DontLearn;
            metrics.IsTraining = isTraining;
            metrics.Epsilon = agent.epsilon;

            if (options.Visual)
            {
                RunVisual(options, game, interpreter, agent, metrics, isTraining);
            }
            else
            {
                RunHeadless(options, game, interpreter, agent, metrics, isTraining);
            }

            if (!string.IsNullOrEmpty(options.SavePath))
                agent.ExportQTable(options.SavePath);
        }

        private static void RunHeadless(RunOptions options, Game game, Interpreter interpreter, Agent agent, TrainingMetrics metrics, bool isTraining)
        {
            int currentDuration = 0;
            int stepsWithoutGreenApple = 0;

            while (metrics.Episode < options.Sessions)
            {
                int boardState = interpreter.GetState(game);
                Direction action = agent.getAction(boardState);
                interpreter.PrintVision(game, action);
                GameStatus status = game.ManageGame(action);
                stepsWithoutGreenApple = status == GameStatus.EatGreenApple ? 0 : stepsWithoutGreenApple + 1;
                bool starved = stepsWithoutGreenApple >= MaxStepsWithoutGreenApple;
                double reward = starved ? interpreter.GetReward(GameStatus.GameOver) : interpreter.GetReward(status);
                bool isDone = status == GameStatus.GameOver ||
                              game.snake.Body.Count == 0 ||
                              starved ||
                              currentDuration + 1 >= MaxSessionSteps;
                int nextState = isDone ? 0 : interpreter.GetState(game);

                if (isTraining)
                    agent.Update(boardState, action, reward, nextState, isDone);

                currentDuration++;
                metrics.CurrentLength = game.snake.Body.Count;
                metrics.CurrentDuration = currentDuration;
                metrics.MaxLength = Math.Max(metrics.MaxLength, metrics.CurrentLength);
                metrics.MaxDuration = Math.Max(metrics.MaxDuration, currentDuration);

                if (isDone)
                {
                    Console.WriteLine($"Game over, length = {metrics.CurrentLength}, duration = {currentDuration}");
                    if (isTraining)
                        agent.UpdateEpsilon();

                    metrics.Episode++;
                    metrics.Epsilon = agent.epsilon;
                    game = new Game();
                    currentDuration = 0;
                    stepsWithoutGreenApple = 0;
                }
            }

            Console.WriteLine($"Game over, max length = {metrics.MaxLength}, max duration = {metrics.MaxDuration}");
            if (!string.IsNullOrEmpty(options.SavePath))
                Console.WriteLine($"Save learning state in {options.SavePath}");
        }

        private static void RunVisual(RunOptions options, Game game, Interpreter interpreter, Agent agent, TrainingMetrics metrics, bool isTraining)
        {
            Raylib.SetTraceLogLevel(TraceLogLevel.None);
            var window = new ManageWindow();
            bool stepByStep = options.StepByStep;
            float moveTimer = 0f;
            float moveInterval = 0.001f;
            int currentDuration = 0;
            int stepsWithoutGreenApple = 0;

            while (!Raylib.WindowShouldClose() && metrics.Episode < options.Sessions)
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
                    metrics.WasExploration = agent.WasExploration;
                    var qValues = agent.GetQValues(boardState);
                    metrics.QUp = qValues.Up;
                    metrics.QDown = qValues.Down;
                    metrics.QLeft = qValues.Left;
                    metrics.QRight = qValues.Right;
                    metrics.CurrentAction = action;
                    interpreter.PrintVision(game, action);
                    GameStatus status = game.ManageGame(action);
                    if (status == GameStatus.EatGreenApple)
                        metrics.GreenApples++;
                    else if (status == GameStatus.EatRedApple)
                        metrics.RedApples++;

                    stepsWithoutGreenApple = status == GameStatus.EatGreenApple ? 0 : stepsWithoutGreenApple + 1;
                    bool starved = stepsWithoutGreenApple >= MaxStepsWithoutGreenApple;
                    double reward = starved ? interpreter.GetReward(GameStatus.GameOver) : interpreter.GetReward(status);
                    isDone = status == GameStatus.GameOver ||
                             game.snake.Body.Count == 0 ||
                             starved ||
                             currentDuration + 1 >= MaxSessionSteps;
                    int nextState = isDone ? 0 : interpreter.GetState(game);

                    if (isTraining)
                    {
                        agent.Update(boardState, action, reward, nextState, isDone);
                    }

                    metrics.LastAction = action.ToString();
                    metrics.CurrentLength = game.snake.Body.Count;
                    if (metrics.CurrentLength > metrics.MaxLength)
                        metrics.MaxLength = metrics.CurrentLength;
                    currentDuration++;
                    metrics.CurrentDuration = currentDuration;
                    metrics.MaxDuration = Math.Max(metrics.MaxDuration, currentDuration);

                    if (isDone)
                    {
                        if (isTraining)
                            agent.UpdateEpsilon();

                        metrics.Epsilon = agent.epsilon;
                        metrics.Episode++;
                        game = new Game();
                        metrics.GreenApples = 0;
                        metrics.RedApples = 0;
                        currentDuration = 0;
                        stepsWithoutGreenApple = 0;
                    }
                }

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.White);

                window.DrawMap(game.map, game.snake);
                window.DrawMetrics(metrics);

                Raylib.EndDrawing();
            }

            Raylib.CloseWindow();
            Console.WriteLine($"Game over, max length = {metrics.MaxLength}, max duration = {metrics.MaxDuration}");
            if (!string.IsNullOrEmpty(options.SavePath))
                Console.WriteLine($"Save learning state in {options.SavePath}");
        }

        private sealed class RunOptions
        {
            public int Sessions { get; init; } = 1;
            public string? SavePath { get; init; }
            public string? LoadPath { get; init; }
            public bool Visual { get; init; } = true;
            public bool DontLearn { get; init; }
            public bool StepByStep { get; init; }
        }

        private static bool TryParseArguments(string[] args, out RunOptions options, out string? error)
        {
            int sessions = 1;
            string? savePath = null;
            string? loadPath = null;
            bool visual = true;
            bool dontLearn = false;
            bool stepByStep = false;
            bool saveProvided = false;

            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "-sessions":
                        if (!TryReadValue(args, ref i, out string sessionsValue) ||
                            !int.TryParse(sessionsValue, out sessions) ||
                            sessions < 1)
                        {
                            options = null!;
                            error = "Invalid value for -sessions: expected a positive integer.";
                            return false;
                        }
                        break;
                    case "-save":
                        if (!TryReadValue(args, ref i, out savePath))
                        {
                            options = null!;
                            error = "Missing value for -save.";
                            return false;
                        }
                        saveProvided = true;
                        break;
                    case "-load":
                        if (!TryReadValue(args, ref i, out loadPath))
                        {
                            options = null!;
                            error = "Missing value for -load.";
                            return false;
                        }
                        break;
                    case "-visual":
                        if (!TryReadValue(args, ref i, out string visualValue) ||
                            (visualValue != "on" && visualValue != "off"))
                        {
                            options = null!;
                            error = "Invalid value for -visual: use on or off.";
                            return false;
                        }
                        visual = visualValue == "on";
                        break;
                    case "-dontlearn":
                        dontLearn = true;
                        break;
                    case "-step-by-step":
                        stepByStep = true;
                        break;
                    case "-h":
                    case "--help":
                        options = null!;
                        error = null;
                        return false;
                    default:
                        options = null!;
                        error = $"Unknown option: {args[i]}";
                        return false;
                }
            }

            if (!saveProvided && !dontLearn)
                savePath = "models/qtable.json";

            options = new RunOptions
            {
                Sessions = sessions,
                SavePath = savePath,
                LoadPath = loadPath,
                Visual = visual,
                DontLearn = dontLearn,
                StepByStep = stepByStep
            };
            error = null;
            return true;
        }

        private static bool TryReadValue(string[] args, ref int index, out string value)
        {
            if (index + 1 >= args.Length)
            {
                value = string.Empty;
                return false;
            }

            value = args[++index];
            return true;
        }

        private static void PrintUsage()
        {
            Console.WriteLine("Usage: ./snake [-sessions <count>] [-save <path>] [-load <path>] [-visual <on|off>] [-dontlearn] [-step-by-step]");
        }
    }
}
