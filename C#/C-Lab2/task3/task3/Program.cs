using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task3
{
    public class Employee
    {
        protected int id;
        protected string name;
        protected int baseSalary;
        private string ssn;
        public Employee(int id, string name, int baseSalary)
        {
            this.id = id;
            this.name = name;
            this.baseSalary = baseSalary;
        }
        public virtual void calculateSalary() { }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID :{id}");
            Console.WriteLine($"Name :{name}");
            Console.WriteLine($"Base Salary:{baseSalary}");
        }

    }
    class Manager : Employee
    {
        private int bonus;
        private int teamSize;
        private int salary;
        public Manager(int id, string name, int baseSalary, int bonus, int teamSize) : base(id, name, baseSalary) 
        { 
            this.bonus= bonus;
            this.teamSize = teamSize;
        }
        public override void calculateSalary() {
            this.salary = this.baseSalary + this.bonus;
        }
        public void DisplayManagerInfo()
        {
            Console.WriteLine($"ID :{id}");
            Console.WriteLine($"Managar Name :{name}");
            Console.WriteLine($"gross salary:{salary}");
            Console.WriteLine($"Team Size:{teamSize}");
        }
            
    }
    class Developer : Employee
    {
        private string language;
        private string[] projects;
        private int salary;
        
        public Developer(int id, string name, int baseSalary,string language, string[] projects) : base(id, name, baseSalary)
        {
            this.language = language;
            this.projects = projects;
        }
        public override void calculateSalary()
        {
            this.salary = baseSalary;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Used language :{language}");
            Console.WriteLine("Projects :"+string.Join(" ", projects));
        }
        
    }
    class Intern : Employee
    {
        private string university;
        private int duration;
        public Intern(int id,string name,int baseSalary,string university, int duration):base(id, name, baseSalary) 
        {
            this.university = university;
            this.duration = duration;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"University :{university}");
            Console.WriteLine($"Duration:{duration} months");
        }
        
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Manager m1 = new Manager(1, "Ahmed", 8000, 2000, 5);
            m1.calculateSalary();
            Console.WriteLine("=== Manager Info ===");
            m1.DisplayManagerInfo();

            Console.WriteLine();

            
            string[] devProjects = { "CRM System", "E-Commerce", "API Service" };
            Developer d1 = new Developer(2, "Sara", 7000, "C#", devProjects);
            d1.calculateSalary();
            Console.WriteLine("=== Developer Info ===");
            d1.DisplayInfo();

            Console.WriteLine();

            
            Intern i1 = new Intern(3, "Omar", 3000, "Cairo University", 6);
            Console.WriteLine("=== Intern Info ===");
            i1.DisplayInfo();

            Console.ReadLine();
        }

    }
}
