using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface__shallow_and_deep_copy_Assignment05.Question01
{
    internal class Circle: ICircle
    {
        public int Area { get; set; }
        public int Radius { get; set; }
        public Circle(int radius)
        {
            Radius = radius;
            Area = (int)(Math.PI * radius * radius);
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle: Radius = {Radius}, Area = {Area}");
        }
    }
}
