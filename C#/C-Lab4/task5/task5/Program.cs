using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task5
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int first = numbers.Find(n => n > 5);
            Console.WriteLine(first);
            List<int> evens = numbers.FindAll(n => n % 2 == 0);
            Console.WriteLine(string.Join("|",evens));
            bool hasNeg = numbers.Exists(n => n < 0);
            Console.WriteLine(hasNeg);
        }
    }
}
