using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    class counter
    {
        private static int totalObjectCreated = 0;
        private int id;
        public counter(int id)
        {
            this.id = id;
            totalObjectCreated++;
        }
        public int getId() { return id; }
        public static int getCount()
        {
            return totalObjectCreated;
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            counter c1 = new counter(1);
            counter c2 = new counter(2);
            counter c3 = new counter(3);
            Console.WriteLine($"totla object created : {counter.getCount()}");
        }
    }
}
