using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public class Rectangle : IShape
    {
        public int Area { get ; set; }

        public void ShowShapeInho()
        {
            Console.WriteLine("Iam Rectangle");
        }
    }
}
