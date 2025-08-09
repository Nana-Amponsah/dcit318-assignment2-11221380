using System;

namespace DCIT318_Assignment2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Task 1: Inheritance & Method Overriding ===");
            Animal generic = new Animal();
            Dog dog = new Dog();
            Cat cat = new Cat();

            generic.MakeSound(); // Some generic sound
            dog.MakeSound();     // Bark
            cat.MakeSound();     // Meow

            // End of Task 1 demonstration.
        }
    }
}
