using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task2
{
    public delegate void NotifyHandler(string message);
    internal class Program
    {
        public static void SendEmail(string message)
        {
            Console.WriteLine("Email sent: "+message);
        }
        public static void SendSMS(string message)
        {
            Console.WriteLine("SMS sent: " + message);
        }
        public static void LogToFile(string message)
        {
            Console.WriteLine("Logged: " + message);
        }
        static void Main(string[] args)
        {
            NotifyHandler notify = SendEmail;
            notify += SendSMS;
            notify += LogToFile;
            notify("Order confirmed!");
            notify -= LogToFile;
            notify("Shipped!");
        }
    }
}
