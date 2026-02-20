using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task5
{
    abstract class Animal
    {
        public abstract void MakeSound();
        public abstract void Move();

    }
    class Dog : Animal
    {
        public Dog() { }
        public override void MakeSound() 
        {
            Console.WriteLine("Woof! Woof!");
        }
        public override void Move() 
        { 
            Console.WriteLine("Running on four legs!"); 
        }
    }
    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow! Meow!");
        }

        public override void Move()
        {
            Console.WriteLine("Walking quietly...");
        }
    }

    class Bird : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Tweet! Tweet!");
        }

        public override void Move()
        {
            Console.WriteLine("Flying in the sky!");
        }
    }
    

    internal class Program
    {
        static void Main(string[] args)
        {
            

            Animal[] animals = new Animal[3];
            animals[0] = new Dog();
            animals[1] = new Cat();
            animals[2] = new Bird();

            foreach (Animal a in animals)
            {
                a.MakeSound();   
                a.Move();
                Console.WriteLine("-----------------");
            }

            Console.ReadLine();
        }

    }
}
