using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface__shallow_and_deep_copy_Assignment05.Question05.using_interface
{
    internal class CircleBehavior:IHasArea
    {
        public double _radius;
        public double Area()
        {
            return Math.PI * _radius * _radius;
        }
        public string Description()
        {
            return $"Circle with radius={_radius} and Area= {Area()}";
        }
    }
}
