using System.Diagnostics;
using System.Dynamic;
using Learn2Slither.src;

class Interpreter
{
    public int GetState(Game game)
    {
        QState up    = GetDirectionState(game, 0, -1);
        QState down  = GetDirectionState(game, 0, 1);
        QState left  = GetDirectionState(game, -1, 0);
        QState right = GetDirectionState(game, 1, 0);

        return Agent.ConvertStateToKey(up, right, down, left);
    }

    private QState GetDirectionState(Game game, int dx, int dy)
    {
        Position head = game.snake.GetSnakeHead();
        int x = head.X + dx;
        int y = head.Y + dy;
        int i = 0;

        while (true)
        {
            CellType type = game.map.GetCell(x, y);

            if (game.snake.Hit(new Position(x, y)))
            {
                if (i == 0) return QState.DangerAt1;
                if (i == 1) return QState.DangerAt2;
                return QState.Nothing; // Le corps bloque la vue derrière lui
            }

            switch (type)
            {
                case CellType.GreenApple:
                    return QState.GreenApple;

                case CellType.RedApple:
                    if (i == 0)
                        return QState.RedApple;
                    x += dx;
                    y += dy;
                    break;

                case CellType.Wall:
                    if (i == 0) return QState.DangerAt1;
                    if (i == 1) return QState.DangerAt2;
                    return QState.Nothing;

                case CellType.Empty:
                    x += dx;
                    y += dy;
                    break;

                default:
                    return QState.Nothing;
            }
            i++;
        }
    }

    public void PrintVision(Game game, Direction action)
    {
        Position head = game.snake.GetSnakeHead();

        int minX = head.X;
        while (game.map.GetCell(minX, head.Y) != CellType.Wall) minX--;

        int maxX = head.X;
        while (game.map.GetCell(maxX, head.Y) != CellType.Wall) maxX++;

        int minY = head.Y;
        while (game.map.GetCell(head.X, minY) != CellType.Wall) minY--;

        int maxY = head.Y;
        while (game.map.GetCell(head.X, maxY) != CellType.Wall) maxY++;

        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                if (x != head.X && y != head.Y)
                {
                    Console.Write(' ');
                    continue;
                }

                if (x == head.X && y == head.Y)
                {
                    Console.Write('H');
                }
                else if (game.snake.Hit(new Position(x, y)))
                {
                    Console.Write('S');
                }
                else
                {
                    char c = game.map.GetCell(x, y) switch
                    {
                        CellType.Wall => 'W',
                        CellType.GreenApple => 'G',
                        CellType.RedApple => 'R',
                        CellType.Empty => '0',
                        _ => ' '
                    };
                    Console.Write(c);
                }
            }
            Console.WriteLine();
        }
        Console.WriteLine();
        Console.WriteLine(action.ToString().ToUpper());
        Console.WriteLine();
    }

    public double GetReward(GameStatus status)
    {
        return status switch
        {
            GameStatus.Nothing => -0.1,
            GameStatus.EatGreenApple => 20.0,
            GameStatus.EatRedApple => -10,
            GameStatus.GameOver => -50,
            _ => 0
        };
    }
}