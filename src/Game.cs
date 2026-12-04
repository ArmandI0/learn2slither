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
        private Position[] posAvailable = new Position[100];

        /// Init Game 
        public Game()
        {
            GenerateApple(CellType.GreenApple);
            GenerateApple(CellType.GreenApple);
            GenerateApple(CellType.RedApple);
        }

        public GameStatus ManageGame(Direction moveDir)
        {
            Position newPosition = snake.GetSnakeHead();
            GameStatus status; 
            newPosition = moveDir switch
            {
                Direction.Up => newPosition.Up(),
                Direction.Left => newPosition.Left(),
                Direction.Down => newPosition.Down(),
                _ => newPosition.Right(),
            };


            if (newPosition.OutOfMap(map.Size) == true || snake.Hit(newPosition) == true)
            {
                return GameStatus.GameOver;
            }
            if(map.GetCell(newPosition) == CellType.GreenApple)
            {
                snake.EatGreenApple(newPosition);
                status = GameStatus.EatGreenApple;
                map.SetCell(newPosition, CellType.Empty);
                GenerateApple(CellType.GreenApple);
            }
            else if(map.GetCell(newPosition) == CellType.RedApple)
            {
                snake.EatRedApple(newPosition);
                status = GameStatus.EatGreenApple;
                if (snake.Body.Count == 0)
                {
                    return GameStatus.GameOver;
                }
                map.SetCell(newPosition, CellType.Empty);
                GenerateApple(CellType.RedApple);
            }
            else
            {
                snake.Move(newPosition);
                status = GameStatus.Nothing;
            }
            return status;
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

    }
}

/// Note : la classe game doit pouvoir lire toutes les classes