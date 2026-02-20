using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace task7
{
    public delegate void TemperatureHandler(string msg, double temp);
    class TemperatureSensor
    {
        public event TemperatureHandler TemperatureHigh;
        public event TemperatureHandler TemperatureLow;
        public void SetTemperature(double temp)
        {
            Console.WriteLine($"\nCurrent Temperature: {temp}°C");

            if (temp > 30)
            {
                TemperatureHigh("High temperature!", temp);
            }
            else if (temp < 10)
            {
                TemperatureLow("Low temperature!", temp);
            }
            else
            {
                Console.WriteLine("Temperature is normal.");
            }
        }
    }
    class TemperatureMonitor
    {
        public void OnHighTemp(string msg, double temp)
        {
            Console.WriteLine($"[MONITOR] ALERT: {msg} ({temp}°C)");
        }

        public void OnLowTemp(string msg, double temp)
        {
            Console.WriteLine($"[MONITOR] NOTICE: {msg} ({temp}°C)");
        }
    }
    class TemperatureLogger
    {
        public void LogHigh(string msg, double temp)
        {
            Console.WriteLine($"[LOGGER] Logged High: {temp}°C");
        }

        public void LogLow(string msg, double temp)
        {
            Console.WriteLine($"[LOGGER] Logged Low: {temp}°C");
        }
    }

    internal class Program

    {

        static void Main(string[] args)
        {
            TemperatureSensor sensor = new TemperatureSensor();
            TemperatureMonitor monitor = new TemperatureMonitor();
            TemperatureLogger logger = new TemperatureLogger();

            sensor.TemperatureHigh += monitor.OnHighTemp;
            sensor.TemperatureHigh += logger.LogHigh;

            sensor.TemperatureLow += monitor.OnLowTemp;
            sensor.TemperatureLow += logger.LogLow;

            sensor.SetTemperature(35);
            sensor.SetTemperature(5);
            sensor.SetTemperature(20);

            Console.ReadLine();
        }
    }
}

