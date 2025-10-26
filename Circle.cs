using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam
{
    public class Circle : IShape
    {
        public int Area { get ; set; }

        public void ShowShapeInho()
        {
            Console.WriteLine("Iam Circle");
        }
    }
}
