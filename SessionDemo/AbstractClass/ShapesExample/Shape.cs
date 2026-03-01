using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionDemo.AbstractClass.ShapesExample
{
    // Abstract class: defines the blueprint for all shapes.
    // Cannot be instantiated directly — new Shape() will NOT compile.
    // Any class inheriting Shape MUST implement Area() and Perimeter().
    public abstract class Shape
    {
        // Concrete property — shared by all shapes, inherited as-is
        public string Color { get; set; } = "Black";

        // Abstract methods — no body here, each shape defines its own
        public abstract double Area();
        public abstract double Perimeter();

        // Concrete method — shared behavior, same for all shapes
        public void Display()
        {
            Console.WriteLine($"  Color: {Color}");
        }
    }
}
