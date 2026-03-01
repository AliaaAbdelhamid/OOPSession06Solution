using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionDemo.AbstractClass.ShapesExample
{
    public class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius) 
        { 
            Radius = radius; 
        }

        // Must implement — Circle's formula for area: π * r²
        public override double Area() => Math.PI * Radius * Radius;

        // Must implement — Circle's formula for perimeter: 2πr
        public override double Perimeter() => 2 * Math.PI * Radius;
    }
}
