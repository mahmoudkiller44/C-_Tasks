using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task6
{
    interface IMovable 
    { 
        void Move(); 
        void Stop(); 
        int GetSpeed(); 
    }
    interface IChargeable
    {
        void Charge();
        int GetCharge();

    }
    class Car : IMovable
    {
        private int speed;
        public Car() { }
        public void Move() 
        { 
            this.speed = 90; 
        }
        public void Stop() 
        { 
            this.speed = 0; 
        }
        public int GetSpeed() { 
            return speed; 
        }
    }
    class Robot : IMovable, IChargeable
    {
        private int speed;
        private int battary;
        public Robot() { }
        public void Move()
        {
            this.speed = 10;
        }
        public void Stop()
        {
            this.speed = 0;
        }
        public int GetSpeed()
        {
            return speed;
        }
        public void Charge()
        {
            this.battary = 100;
        }
        public int GetCharge()
        {
            return this.battary;
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            IMovable car = new Car();
            car.Move();
            Console.WriteLine("Car speed: " + car.GetSpeed());
            car.Stop();
            Console.WriteLine("Car speed after stop: " + car.GetSpeed());

            Console.WriteLine("-------------------");

            Robot robot = new Robot();
            robot.Move();
            robot.Charge();
            Console.WriteLine("Robot speed: " + robot.GetSpeed());
            Console.WriteLine("Robot battery: " + robot.GetCharge());

            Console.ReadLine();
        }

    }
}
