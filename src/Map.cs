
namespace Learn2Slither.src
{
    public enum CellType
    {
        Empty,      // Valeur 0 : toutes les cases auront cette valeur par défaut !
        GreenApple,
        RedApple,
        Wall,
    }

    public class Map
    {
        private readonly CellType[,] _grid; /// Allocation dynamique via le constructeur 
        public int Size { get; }    /// Propriété en lecture seule

        public Map(int size)
        {
            Size = size;
            _grid = new CellType[size, size];
        }

        public CellType GetCell(int x, int y)
        {
            if (x < 0|| y < 0  || x >= Size || y >= Size)
            {
                return CellType.Wall;
            }
            return _grid[x, y];
        }
        public CellType GetCell(Position pos)
        {
            if (pos.OutOfMap(Size))
            {
                return CellType.Wall;
            }
            return _grid[pos.X, pos.Y];
        }
        public void SetCell(Position pos, CellType type) => _grid[pos.X, pos.Y] = type;
        public IEnumerable<Position> AllPositions()
        {
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                    yield return new Position(x, y);
        }
    }
    
}