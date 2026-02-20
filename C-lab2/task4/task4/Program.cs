using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task4
{
    class Shape
    {
        protected double perimeter;
        protected double area;
        public Shape() { }
        public virtual double CalculateArea()
        {
            return 0;
        }
        public virtual double CalculatePerimeter() { return 0; }
        public double Area
        {
            get { return area; }
            set { area = value; }
        }
        public double Perimeter
        {
            get { return perimeter; }
            set { perimeter = value; }
        }

    }
    class Circle : Shape
    {
        private double radius;
        public Circle(double radius) :base(){
            this.radius = radius;
        }
        public override double CalculateArea() {
            this.Area = Math.PI * radius * radius;
            return this.Area;
        }
        public override double CalculatePerimeter()
        {
            this.Perimeter = 2 * Math.PI * radius;
            return this.Perimeter;
        }

    }
    class Rectangle : Shape
    {
        private double width;
        private double height;

        public Rectangle(double width, double height) : base()
        {
            this.width = width;
            this.height = height;
        }

        public override double CalculateArea()
        {
            this.Area = width * height;
            return this.Area;
        }

        public override double CalculatePerimeter()
        {
            this.Perimeter = 2 * (width + height);
            return this.Perimeter;
        }
    }

    class Triangle : Shape
    {
        private double a;
        private double b;
        private double c;

        public Triangle(double a, double b, double c) : base()
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public override double CalculateArea()
        {
            double s = (a + b + c) / 2;
            this.Area = Math.Sqrt(s * (s - a) * (s - b) * (s - c));
            return this.Area;
        }

        public override double CalculatePerimeter()
        {
            this.Perimeter = a + b + c;
            return this.Perimeter;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Shape[] shapes = new Shape[3];

            shapes[0] = new Circle(5);
            shapes[1] = new Rectangle(4, 6);
            shapes[2] = new Triangle(3, 4, 5);

            foreach (Shape s in shapes)
            {
                Console.WriteLine("Area: " + s.CalculateArea());
                Console.WriteLine("Perimeter: " + s.CalculatePerimeter());
                Console.WriteLine("---------------------");
            }

            Console.ReadLine();
        }

    }
}
