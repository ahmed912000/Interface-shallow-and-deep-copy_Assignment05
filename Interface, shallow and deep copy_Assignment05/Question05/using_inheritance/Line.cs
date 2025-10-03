using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface__shallow_and_deep_copy_Assignment05.Question05.using_inheritance
{
    internal class Line: Shape
    {
        public Line(double width, double height) : base(width, height)
        {
        }
        public override double Area()
        {
            return 0.0;
        }
    }
}
