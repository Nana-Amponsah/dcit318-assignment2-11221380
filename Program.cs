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

            generic.MakeSound();
            dog.MakeSound();
            cat.MakeSound();

            Console.WriteLine("\n=== Task 2: Abstract Classes and Methods ===");
            Shape circle = new Circle(5); // radius 5
            Shape rectangle = new Rectangle(4, 6); // width 4, height 6

            Console.WriteLine($"Circle area: {circle.GetArea():F2}");
            Console.WriteLine($"Rectangle area: {rectangle.GetArea():F2}");
        }
    }
}
