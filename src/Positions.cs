

namespace Learn2Slither.src
{
    /// <summary>
    /// Permets de stocker les coordonées d'un point
    /// </summary>
    /// <param name="X"></param>
    /// <param name="Y"></param>
    public record struct Position(int X, int Y)
    {
        /// <summary>
        /// Vérifie si la position est dans la grille.
        /// </summary>
        /// <param name="GridSize"> Taille de la grille </param>
        /// <returns> Retourne false si la position est dans la grille et true si en dehors. </returns>
        public Boolean OutOfMap(int GridSize)
        {
            if (X >= GridSize || X < 0 || Y >= GridSize || Y < 0)
            {
                return true;
            }
            return false;
        }

        public Position Up() => new(X, Y - 1);
        public Position Down() => new(X, Y + 1);
        public Position Left() => new(X - 1, Y);
        public Position Right() => new(X + 1, Y);
    }


    public enum Direction
    {
        Up,
        Right,
        Down,
        Left
    }
}