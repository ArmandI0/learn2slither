using System.Diagnostics;
using System.Dynamic;
using Learn2Slither.src;


/// L'interpreteur doit envoyer les infos à l'agent
/// 
/// 
/// 
class Interpreter
{

    public int GetState(Game game)
    {
        QState up    = GetDirectionState(game, 0, -1);
        QState down  = GetDirectionState(game, 0, 1);
        QState left  = GetDirectionState(game, -1, 0);
        QState right = GetDirectionState(game, 1, 0);

        return ((int)up << 6) | ((int)right << 4) | ((int)down << 2) | (int)left;
    }

    private QState GetDirectionState(Game game, int dx, int dy)
    {
        Position head = game.snake.GetSnakeHead();
        int x = head.X + dx;
        int y = head.Y + dy;

        while (true)
        {
            CellType type = game.map.GetCell(x, y);
            if (game.snake.Hit(new Position(x, y)) == true)
            {
                return QState.Danger;
            }
            switch (type)
            {
                case CellType.GreenApple:
                    return QState.GreenApple;

                case CellType.RedApple:
                    return QState.RedApple;

                case CellType.Wall:
                    return QState.Danger;

                case CellType.Empty:
                    x += dx;
                    y += dy;
                    break;
            }
        }
    }

    public double GetReward(GameStatus status)
    {
        return status switch
        {
            GameStatus.Nothing => -0.1,
            GameStatus.EatGreenApple => 10.0,
            GameStatus.EatRedApple => -2,
            GameStatus.GameOver => -50,
        };
    }

}

// QState up    = GetDirectionState(game, 0, -1); // Haut
// QState down  = GetDirectionState(game, 0, 1);  // Bas
// QState left  = GetDirectionState(game, -1, 0); // Gauche
// QState right = GetDirectionState(game, 1, 0);  // droite