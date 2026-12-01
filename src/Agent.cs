
using System.ComponentModel;
using System.Data;

namespace Learn2Slither.src
{
    public enum QState
    {
        Nothing,
        Danger,
        RedApple,
        GreenApple,
    }
    class QElement
    {           private double _Left = 0;
        private double _Right = 0;
        private double _Up = 0;
        private double _Down = 0;

        public double GetMax()
        {
            return Math.Max(Math.Max(_Left, _Right), Math.Max(_Up, _Down));
        }

        public Direction GetBestMove()
        {
            double max = Math.Max(Math.Max(_Left, _Right), Math.Max(_Up, _Down));

            var meilleures = new List<Direction>(4);
            if (_Left == max) meilleures.Add(Direction.Left);
            if (_Right == max) meilleures.Add(Direction.Right);
            if (_Up == max) meilleures.Add(Direction.Up);
            if (_Down == max) meilleures.Add(Direction.Down);

            return meilleures[Random.Shared.Next(meilleures.Count)];
        }

        // Permet d'écrire element[Direction.Left] = ...
        public double this[Direction dir]
        {
            get => dir switch
            {
                Direction.Left => _Left,
                Direction.Right => _Right,
                Direction.Up => _Up,
                Direction.Down => _Down,
                _ => 0
            };
            set
            {
                switch (dir)
                {
                    case Direction.Left: _Left = value; break;
                    case Direction.Right: _Right = value; break;
                    case Direction.Up: _Up = value; break;
                    case Direction.Down: _Down = value; break;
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
        private double epsilon = 0.8;
        private double alpha = 0.1;   // Facteur d'apprentissage
        private double gamma = 0.95;  // Importance des récompenses futures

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
            if (Random.Shared.NextDouble() < epsilon)
            {
                return (Direction)Random.Shared.Next(0, 4);
            }
            else
            {
                return current.GetBestMove();
            }
            
        }

        public int ConvertStateToKey(QState up, QState right, QState down, QState left)
        {
            return ((((int)up * StateBase + (int)right) * StateBase + (int)down) * StateBase) + (int)left;
        }

        private QElement GetOrCreate(int state)
        {
            if (!_stateList.TryGetValue(state, out QElement element))
            {
                element = new QElement();
                _stateList[state] = element;
            }
            return element;
        }
    }
}
