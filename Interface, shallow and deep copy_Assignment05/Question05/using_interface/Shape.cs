using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface__shallow_and_deep_copy_Assignment05.Question05.using_interface
{
    internal class Shape
    {
        private IShape _behavior;
        public bool  HasArea { get; set; }
        public bool HasLength { get; set; }
        public Shape(IShape shape)
        {
            _behavior = shape;
        }
        public double? Area()
        {
            if (HasArea)
            {
                return ((IHasArea)_behavior).Area();
            }
            else
            {
                return null;
            }
        }
        public double? Length()
        {
            if(HasLength)
            {
                return ((IHasLength)_behavior).Length();
            }
            else
            {
                return null;
            }
        }
        public string ToString()
        {
            return _behavior.Description();
        }
    }
}
