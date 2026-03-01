using Common;
using SessionDemo.AbstractClass.Animals;
using SessionDemo.AbstractClass.ShapesExample;
using SessionDemo.ExtensionMethods;
using SessionDemo.PartialClass;

namespace SessionDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Abstarct Class 


            //Circle circle = new Circle(5);
            //Rectangle rectangle = new Rectangle(4, 6);

            //// Each shape calculates Area() and Perimeter() differently
            //Console.WriteLine($"Circle (r=5):");
            //Console.WriteLine($"  Area = {circle.Area():F2}");
            //Console.WriteLine($"  Perimeter = {circle.Perimeter():F2}");
            //circle.Display(); // Shared method from abstract base class

            //Console.WriteLine($"Rectangle (4x6):");
            //Console.WriteLine($"  Area = {rectangle.Area():F2}");
            //Console.WriteLine($"  Perimeter = {rectangle.Perimeter():F2}");
            //rectangle.Display();



            #endregion

            #region Abstract Class — Polymorphism

            //// Array of Shape — holds any derived type
            //Shape[] shapes = new Shape[]
            //{
            //    new Circle(3),
            //    new Rectangle(5, 4),
            //    new Circle(7)
            //};

            //double totalArea = 0;
            //foreach (Shape shape in shapes)
            //{
            //    totalArea += shape.Area();
            //    Console.WriteLine($"{shape.GetType().Name} Area = {shape.Area():F2}");
            //}
            //Console.WriteLine($"  Total Area = {totalArea:F2}");

            #endregion

            #region Abstract Class — All Member Types

            //Dog dog = new Dog("Dog01", 3);
            //Cat cat = new Cat("Cat01", 2);

            //DefineAnimal(cat);
            //DefineAnimal(dog);

            #endregion

            #region Partial Class 

            //Employee emp = new Employee(1, "Ahmed", "IT", 5000);

            //// Accessed From Employee.cs
            //Console.WriteLine($"  Id: {emp.Id}");
            //Console.WriteLine($"  Name: {emp.Name}");
            //Console.WriteLine($"  Department: {emp.Department}");
            //Console.WriteLine($"  Salary: {emp.Salary:C}");

            //// Accessed From Employee.Functions.cs
            //emp.DisplayInfo();

            #endregion

            #region Partial Method 

            //Order order = new Order(1, "Laptop", 999.99m);
            //Console.WriteLine($"Order created: {order}");

            #endregion

            #region  Extension Methods

            #region Example 01
            //int number = 100;
            //Console.WriteLine(number);
            //Console.WriteLine(number.IsEven());
            //Console.WriteLine(number.IsOdd());

            #endregion

            #region Example 02

            //Product product01 = new Product("Laptop", 20000.00m);
            //Console.WriteLine(product01.Name);
            //Console.WriteLine(product01.Price);
            //decimal priceAfterDiscount =  product01.ApplyDiscount(20);
            //Console.WriteLine($"Price After Discount =  {priceAfterDiscount}");

            //decimal priceAfterTax = product01.ApplyTax(14);
            //Console.WriteLine($"Price After Tax =  {priceAfterTax}");
            #endregion

            #region Example 03

            //Cat cat = new Cat("A", 5);
            //cat.GetAnimalType();


            //Document document = new Document();
            //document.GetInfo("Hello From Document");

            //Invoice invoice = new Invoice();
            //invoice.GetInfo("Hello From Invoice");

            #endregion

            #endregion
        }

        public static void DefineAnimal(Animal animal)
        {
            Console.WriteLine($"{animal.GetType().Name} : ");
            Console.WriteLine($"  Name: {animal.Name}, Age: {animal.Age}");
            Console.WriteLine($"  Sound: {animal.MakeSound()}");   // abstract — each animal defines its own
            Console.WriteLine($"  Move: {animal.Move()}");          // virtual — Dog overrides with custom behavior
            Console.WriteLine($"  Info: {animal.GetInfo()}");       // concrete — same for all animals

        }
    }
}
