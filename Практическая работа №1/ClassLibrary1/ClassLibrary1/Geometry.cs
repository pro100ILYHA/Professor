using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace MathTaskClassLibrary
{
    public class Geometry
    {
        public int RectangleArea(int a, int b)
        {
            return a * b;
        }
        public int RectangleSum(int a, int b)
        {
            return a + b;
        }
        public int RectangleSubstraction(int a, int b)
        {
            return a - b;
        }
        public int RectangleShare(int a, int b)
        {
            return a / b;
            if (b == 0)
            {
                Console.WriteLine("Ошибка"); ;
            }
        }
    }
}