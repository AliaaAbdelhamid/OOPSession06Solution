using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionDemo.AbstractClass.Animals
{
    public class Dog : Animal
    {
        public Dog(string name, int age) : base(name, age) { }

        // Required: abstract method must be implemented
        public override string MakeSound() => "Woof!";

        // Optional: virtual method — Dog chooses to override
        public override string Move() => "Running on 4 legs";
    }
}
