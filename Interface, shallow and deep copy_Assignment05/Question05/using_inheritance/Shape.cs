using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface__shallow_and_deep_copy_Assignment05.Question05.using_inheritance
{
    internal class Shape
    {
        public double Width { get; }
        public double Height { get; }

        public Shape(double width, double height)
        {
            Width = width;
            Height = height;
        }
        public virtual double Area()
        {
            return Width*Height;
        }
    }
}
