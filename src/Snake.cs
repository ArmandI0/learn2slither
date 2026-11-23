using System.Security.Cryptography.X509Certificates;

namespace Learn2Slither.src
{
    class Snake
    {
        private List<Position> _snakeBody;
        public IReadOnlyList<Position> Body => _snakeBody;

        public Snake()
        {

            _snakeBody = new List<Position>
            {
                new Position( Random.Shared.Next(0, ManageWindow.gridSize), Random.Shared.Next(0, ManageWindow.gridSize))  
            };
            int diretion = Random.Shared.Next(0, 4);
            Position newPosition;

            while(_snakeBody.Count < 3)
            {
                newPosition = diretion switch
                {
                    0 => _snakeBody[0].Up(),
                    1 => _snakeBody[0].Right(),
                    2 => _snakeBody[0].Down(),
                    _ => _snakeBody[0].Left()
                };
                if (newPosition.OutOfMap(ManageWindow.gridSize) == true || Hit(newPosition) == true)
                {
                    diretion++;
                    if (diretion > 3) {diretion = 0;}
                }
                else
                {
                    _snakeBody.Insert(0, newPosition);
                    diretion = Random.Shared.Next(0, 4);
                }
            }
        }
        /// <summary>
        /// Check permettant de savoir si la case fait partie du serpent
        /// </summary>
        /// <param name="cell"></param>
        /// <returns> True si la case fait partie du serpent, sinon false </returns>
        public Boolean Hit(Position cell)
        {
            return _snakeBody.Contains(cell);
        }
    }
}