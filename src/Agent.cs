using System.ComponentModel;
using System.Data;
using System.Text.Json;
namespace Learn2Slither.src
{
    public enum QState
    {
        Nothing,
        DangerAt1,
        DangerAt2,
        RedApple,
        GreenApple,
    }
    class QElement
    {
        public double Left { get; set; }
        public double Right { get; set; }
        public double Up { get; set; }
        public double Down { get; set; }

        public double GetMax()
        {
            return Math.Max(Math.Max(Left, Right), Math.Max(Up, Down));
        }

        public Direction GetBestMove()
        {
            double max = GetMax();

            var meilleures = new List<Direction>(4);
            if (Left == max) meilleures.Add(Direction.Left);
            if (Right == max) meilleures.Add(Direction.Right);
            if (Up == max) meilleures.Add(Direction.Up);
            if (Down == max) meilleures.Add(Direction.Down);

            return meilleures[Random.Shared.Next(meilleures.Count)];
        }

        public double this[Direction dir]
        {
            get => dir switch
            {
                Direction.Left => Left,
                Direction.Right => Right,
                Direction.Up => Up,
                Direction.Down => Down,
                _ => 0
            };
            set
            {
                switch (dir)
                {
                    case Direction.Left: Left = value; break;
                    case Direction.Right: Right = value; break;
                    case Direction.Up: Up = value; break;
                    case Direction.Down: Down = value; break;
                }
            }
        }
    }
    class Agent
    {

        private Dictionary<int, QElement> _stateList = new();
        private static readonly int StateBase = Enum.GetValues<QState>().Length;
        /// <summary>
        ///  Ratio entre l'exploration et l'exploitation
        /// </summary>
        private double _epsilon = 0.8;
        private double alpha = 0.1;   // Facteur d'apprentissage
        private double gamma = 0.95;  // Importance des récompenses futures

        public double epsilon => _epsilon;
        public bool WasExploration { get; private set; }

        public void Update(int state, Direction action, double reward, int nextState, bool gameOver = false)
        {
            QElement currentQ = GetOrCreate(state);

            double maxFutureQ;
            if (gameOver == true)
            {
                maxFutureQ = 0.0;
            }
            else
            {
                maxFutureQ = GetOrCreate(nextState).GetMax();
            }

            // Formule : Q(s,a) = Q(s,a) + alpha * (reward + gamma * max(Q(s',a')) - Q(s,a))
            double oldQ = currentQ[action];
            currentQ[action] = oldQ + alpha * (reward + gamma * maxFutureQ - oldQ);
        }

        public Direction getAction(int state)
        {
            QElement current = GetOrCreate(state);
            WasExploration = Random.Shared.NextDouble() < _epsilon;
            if (WasExploration)
            {
                return (Direction)Random.Shared.Next(0, 4);
            }
            else
            {
                return current.GetBestMove();
            }
            
        }

        public static int ConvertStateToKey(QState up, QState right, QState down, QState left)
        {
            return ((((int)up * StateBase + (int)right) * StateBase + (int)down) * StateBase) + (int)left;
        }

        private QElement GetOrCreate(int state)
        {
            if (!_stateList.TryGetValue(state, out var element))
            {
                element = new QElement();
                _stateList[state] = element;
            }
            return element;
        }

        public void UpdateEpsilon()
        {
            _epsilon = Math.Max(0.01, _epsilon * 0.999);
        }

        public (QState Up, QState Right, QState Down, QState Left) DecodeKey(int key)
        {
            QState left = (QState)(key % StateBase);
            key /= StateBase;
            QState down = (QState)(key % StateBase);
            key /= StateBase;
            QState right = (QState)(key % StateBase);
            key /= StateBase;
            QState up = (QState)(key % StateBase);

            return (up, right, down, left);
        }

        public void ExportQTable(string filePath)
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var exportData = new
            {
                Context = new
                {
                    ExportDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    KnownStates = _stateList.Count,
                    Epsilon = Math.Round(_epsilon, 4),
                    Alpha = alpha,
                    Gamma = gamma
                },
                States = _stateList
                    .OrderBy(kv => kv.Key)
                    .Select(kv =>
                    {
                        var (up, right, down, left) = DecodeKey(kv.Key);
                        QElement q = kv.Value;

                        bool isTie = q.Up == q.Right && q.Right == q.Down && q.Down == q.Left;

                        return new
                        {
                            Key = kv.Key,
                            Vision = $"Up: {up} | Right: {right} | Down: {down} | Left: {left}",
                            BestMove = isTie ? "Egalite" : q.GetBestMove().ToString(),
                            QValues = new
                            {
                                Up = Math.Round(q.Up, 3),
                                Right = Math.Round(q.Right, 3),
                                Down = Math.Round(q.Down, 3),
                                Left = Math.Round(q.Left, 3)
                            }
                        };
                    })
                    .ToList()
            };


            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(filePath, JsonSerializer.Serialize(exportData, options));
        }
        private class QTableData
        {
            public QContextData? Context { get; set; }
            public List<QStateEntry>? States { get; set; }
        }

        private class QContextData
        {
            public double Epsilon { get; set; }
            public double Alpha { get; set; }
            public double Gamma { get; set; }
        }

        private class QStateEntry
        {
            public int Key { get; set; }
            public QElement? QValues { get; set; }
        }

        public bool LoadQTable(string filePath, bool restoreHyperparameters = false)
        {
            if (!File.Exists(filePath))
                return false;

            string json = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<QTableData>(json);

            if (data?.States == null)
                return false;

            _stateList.Clear();

            foreach (var entry in data.States)
            {
                if (entry.QValues != null)
                {
                    _stateList[entry.Key] = entry.QValues;
                }
            }

            if (restoreHyperparameters && data.Context != null)
            {
                _epsilon = data.Context.Epsilon;
                alpha = data.Context.Alpha;
                gamma = data.Context.Gamma;
            }

            return true;
        }

        public void SetEpsilon(double value)
        {
            _epsilon = Math.Clamp(value, 0.0, 1.0);
        }

        public (double Up, double Down, double Left, double Right) GetQValues(int state)
        {
            if (!_stateList.TryGetValue(state, out var qValues))
                return (0, 0, 0, 0);

            return (qValues.Up, qValues.Down, qValues.Left, qValues.Right);
        }
    }
}
