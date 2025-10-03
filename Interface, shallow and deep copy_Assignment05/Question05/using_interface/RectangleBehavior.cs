using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface__shallow_and_deep_copy_Assignment05.Question05.using_interface
{
    internal class RectangleBehavior:IHasArea
    {
        public double  _width { get; set; }
        public double _height { get; set; }
        public string Description()
        {
            return $"Rectangle with width={_width} and Height= {_height} and Area= {Area()}";
        }
        public double Area()
        {
            return _width * _height;
        }
    }
}
