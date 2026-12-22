using System;
using System.Collections.Generic;
using System.Text;

namespace Task_28
{
    internal class Rectangle
    {
        private float _width;
        private float _height;
        public Rectangle(float width, float height)
        {
            _width = width;
            _height = height;
        }
        public float GetSquare() => _width * _height;
        public float GetPerimeter() => 2 * (_width + _height);
    }
}
