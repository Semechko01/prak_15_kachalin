using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace prak_15_kachalin
{
    public class CompInt
    {
        public double a;
        public double b;
        public CompInt(double one,double two)
        {
            a = one;
            b = two;
        }
        public CompInt Plus(CompInt chisla)
        {
            return new CompInt(a + chisla.a, b + chisla.b);
        }

        public CompInt Minus(CompInt chisla)
        {
            return new CompInt(a - chisla.a, b - chisla.b);
        }

        public CompInt Ymno(CompInt chisla)
        {
            double one = a * chisla.a - b * chisla.b;
            double two = a * chisla.b + b * chisla.a;
            return new CompInt(one, two);
        }

        public void PrintResult(Label text)
        {
            if (b == 0)
                text.Text = $"{a}";
            else if (b > 0)
                text.Text = $"{a} + {b}i";
            else
                text.Text = $"{a} - {Math.Abs(b)}i";
        }
    }
}
