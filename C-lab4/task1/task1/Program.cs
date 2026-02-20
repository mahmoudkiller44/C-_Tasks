using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task1
{
    public delegate double MathOperation(double a, double b);
    class Calculator
    {
        public static double Add(double m,double n)
        {
            return m + n;
        }
        public static double Divide(double m, double n)
        {
            return m / n;
        }
        public static double Multiply(double m, double n)
        {
            return m* n;
        }
        public static double Subtract(double m,double n)
        {
            return m - n;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MathOperation operation = Calculator.Divide;
            double result = operation(15, 10);
            Console.WriteLine(result);
            operation = Calculator.Multiply; 
            result = operation(15, 10);
            Console.WriteLine(result);
        }
    }
}
