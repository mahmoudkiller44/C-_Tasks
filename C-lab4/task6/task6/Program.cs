using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task6
{
    class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public Person(int id, string name, int age)
        {
            this.Id = id;
            this.Name = name;
            this.Age = age;
        }
        public void Display()
        {
            Console.WriteLine("Name :" + Name);
            Console.WriteLine("ID :" + Id);
        }
    }
    internal class Program
    {
        static void DisplayList(List<Person> list)
        {
            foreach (var p in list)
            {
                p.Display();
            }
        }
        static void Main(string[] args)
        {
            var people = new List<Person>
            {
                new Person(1, "Ahmed",22),
                new Person(2, "Mohamed",24),
                new Person(3, "Aly",23),
                new Person(4, "Mahmoud",27)
            };
            people.Sort((a, b) => a.Age.CompareTo(b.Age));
            Console.WriteLine("Sorted by age:(asc)");
            DisplayList(people);
            people.Sort((a, b) => b.Age.CompareTo(a.Age));
            Console.WriteLine("Sorted by age:(desc)");
            DisplayList(people);
            people.Sort((a, b) => a.Name.CompareTo(b.Name));
            Console.WriteLine("Sorted by Name:(asc)");
            DisplayList(people);

        }
    }
}
