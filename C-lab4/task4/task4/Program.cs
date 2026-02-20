using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task4
{
    
    internal class Program
    {

        public delegate bool NumberFilter(int n);
        public static int[] FilterArray(int[] array, NumberFilter filter)
        {
            List<int> list = new List<int>();
            foreach (int item in array)
            {
                if (filter(item))
                {
                    list.Add(item);
                }
            }
            return list.ToArray();
        }
        public static void Display(int[] arr)
        {
            Console.WriteLine(string.Join("|", arr));
        }
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int[] evens = FilterArray(numbers, delegate (int n) { return n % 2 == 0; });
            Display(evens);
        }
    }
}
