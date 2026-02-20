using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task1
{
    public class Date
    {
        private int year;
        private int month; private int day;
        public Date(int year,int month,int day)
        {
            this.year = year;
            this.month = month;
            this.day = day;
        }
        public Date() : this(1990, 1, 1) { }
        public Date(int year):this(year, 1, 1) { }
        public Date(int year,int month):this(year,month,1) { }
        public void printDate()
        {
            Console.WriteLine($"{year}/{month}/{day}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Date d1=new Date();
            d1.printDate();
            Date d2 = new Date(2026);
            d2.printDate();
            Date d3 = new Date(2026, 2);
            d3.printDate();
            Date d4 = new Date(2026,2,2); 
            d4.printDate();
        }
    }
}
