using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Game
{
    internal class SnakePart
    {
        UIElement element;
        public UIElement Element
        { 
            get { return element; } 
            set { element = value; }
        }
        Point position;
        public Point Position
        {
            get { return position; }
            set { position = value; }
        }
        bool isHead;
        public bool IsHead
        {
            get { return isHead; }
            set { isHead = value; }
        }
    }
    enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }
}
