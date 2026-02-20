using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace task3
{
    public delegate bool IntFilter(int value);
    internal class Program
    {
        public static bool IsEven(int n)
        {
            return(n % 2 == 0);
        }
        public static bool IsOdd(int n)
        {
            return n % 2 != 0;
        }
        public static bool IsPrime(int n)
        {
            if (n < 2) return false;

            for (int i = 2; i <= n / 2; i++)
            {
                if (n % i == 0)
                    return false;
            }

            return true;
        }

        public static int[] FilterArray(int[] array,IntFilter filter)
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
            Display(numbers);
            int[] evens = FilterArray(numbers, IsEven);
            Display(evens);
            int[] odds = FilterArray(numbers, IsOdd);
            Display(odds);
            int[] primes = FilterArray(numbers, IsPrime);
            Display(primes);
        }
    }
}
