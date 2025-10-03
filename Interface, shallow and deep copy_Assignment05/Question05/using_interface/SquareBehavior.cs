using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface__shallow_and_deep_copy_Assignment05.Question05.using_interface
{
    internal class SquareBehavior:IHasArea
    {
        public double _side;

        public double Area()
        {
            return _side * _side;
        }
        public string Description()
        {
            return $"Square with side={_side} and Area= {Area()}";
        }
    }
}
