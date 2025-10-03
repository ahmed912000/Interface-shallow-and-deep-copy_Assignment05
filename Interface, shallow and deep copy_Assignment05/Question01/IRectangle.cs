using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface__shallow_and_deep_copy_Assignment05.Question01
{
    internal interface IRectangle: IShape
    {
        public int Width { get; set; }
        public int Height { get; set; }
        void DisplayShapeInfo()
        {
            Console.WriteLine($"Area = {Area}");
        }

    }
}
