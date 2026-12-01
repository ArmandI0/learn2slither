using System.Diagnostics.Contracts;

namespace Learn2Slither.src
{
    public enum GameStatus
    {
        Nothing,
        EatGreenApple,
        EatRedApple,
        GameOver,
    }
    class Game
    {
        public Map map { get ; } = new(10);
        public Snake snake { get ; } = new Snake();
        private GameStatus _status = GameStatus.Nothing;
        private Position[] posAvailable = new Position[100];

        /// Init Game 
        public Game()
        {
            GenerateApple(CellType.GreenApple);
            GenerateApple(CellType.GreenApple);
            GenerateApple(CellType.RedApple);
        }

        public void ManageGame(Direction moveDir)
        {
            Position newPosition = snake.GetSnakeHead();

            newPosition = moveDir switch
            {
                Direction.Up => newPosition.Up(),
                Direction.Left => newPosition.Left(),
                Direction.Down => newPosition.Down(),
                _ => newPosition.Right(),
            };


            if (newPosition.OutOfMap(map.Size) == true || snake.Hit(newPosition) == true)
            {
                _status = GameStatus.GameOver;
            }
            if(map.GetCell(newPosition) == CellType.GreenApple)
            {
                snake.EatGreenApple(newPosition);
                _status = GameStatus.EatGreenApple;
            }
            else if(map.GetCell(newPosition) == CellType.RedApple)
            {
                snake.EatRedApple(newPosition);
                _status = GameStatus.EatGreenApple;
                if (snake.Body.Count == 0)
                {
                    _status = GameStatus.GameOver;
                }
            }
            else
            {
                snake.Move(newPosition);
                _status = GameStatus.Nothing;
            }
        }

        private void GenerateApple(CellType appleType)
        {
            int numberOfPosAv = 0;
            foreach (Position pos in map.AllPositions())
            {
                if (map.GetCell(pos) == CellType.Empty && snake.Hit(pos) == false)
                {
                    posAvailable[numberOfPosAv] = pos;
                    numberOfPosAv++;
                }
            }
            if (numberOfPosAv != 0)
            {
                Position applePos = posAvailable[Random.Shared.Next(0, numberOfPosAv)];
                map.SetCell(applePos, appleType);
            }
        }

        public GameStatus GameOver() => _status;
    }
}

/// Note : la classe game doit pouvoir lire toutes les classes