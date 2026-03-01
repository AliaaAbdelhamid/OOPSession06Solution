
namespace SessionDemo.AbstractClass.ShapesExample
{
    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        // Rectangle's own formulas
        public override double Area() => Width * Height;
        public override double Perimeter() => 2 * (Width + Height);
    }
}
