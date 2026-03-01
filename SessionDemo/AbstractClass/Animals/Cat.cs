using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionDemo.AbstractClass.Animals
{
    public class Cat : Animal
    {
        public Cat(string name, int age) : base(name, age) { }

        // Required: must implement abstract MakeSound()
        public override string MakeSound() => "Meow!";

        // Optional: Cat also overrides Move() with its own behavior
        public override string Move() => "Walking silently";
    }
}
