namespace Learn2Slither.src
{
    class Game
    {
        public Map map { get ; } = new(10);
        public Snake snake { get ; } = new Snake();
        private Position[] posAvailable = new Position[100];

        /// Init Game 
        public void InitGame()
        {
            /// Initialisation des pommes
            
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
                
            }
            else
            {
                snake.Move(newPosition);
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
    }
}

/// Note : la classe game doit pouvoir lire toutes les classes