using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task7
{
    class Student
    {
        private int age;
        
        private int id;
        public Student(int age, string name, int id)
        {
            this.Age = age;
            this.Name = name;
            this.id = id;
        }
        public int Age
        {
            set { if (value >= 16 && value <= 50)
                {
                    age = value;
                }
                else
                {
                    Console.WriteLine("Invalid age!");
                }
            }
            get { return age; }
        }
        public int Id
        {
            get { return id; }
        }
        public string Name { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student(20, "Ahmed", 101);

            Console.WriteLine("Student Info:");
            Console.WriteLine("ID: " + s1.Id);
            Console.WriteLine("Name: " + s1.Name);
            Console.WriteLine("Age: " + s1.Age);

            Console.WriteLine("\nTrying invalid age...");
            s1.Age = 10;  

            Console.WriteLine("Age after invalid set: " + s1.Age);

            Console.ReadLine();
        }

    }
}
