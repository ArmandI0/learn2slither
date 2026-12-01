
using System.ComponentModel;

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
    {   
        private int _KeyState = -1;
        private int _Left = 0;
        private int _Right = 0;
        private int _Up = 0;
        private int _Down = 0; 
        public QElement(QState up, QState right, QState down, QState left)
        {
            _KeyState = ((int)up << 6) | ((int)right << 4) | ((int)down << 2) | (int)left;
        }
        public static implicit operator int(QElement element) => element._KeyState;
    }
    class Agent
    {
    }
}
