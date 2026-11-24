namespace Learn2Slither.src
{
    class Game
    {
        public Map map { get ; } = new(10);
        public Snake snake { get ; } = new Snake();

        /// Init Game 
        public void InitGame()
        {
            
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
    }
}

/// Note : la classe game doit pouvoir lire toutes les classes