using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionDemo.AbstractClass.Animals
{
    public abstract class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }

        // Protected constructor — only derived classes can call this
        protected Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }

        // Abstract: no default behavior — every animal sounds different
        public abstract string MakeSound();

        // Virtual: has a default, but derived classes CAN customize it
        public virtual string Move() => "Moving...";

        // Concrete: same logic for all animals — no need to override
        public string GetInfo() => $"{Name} is {Age} years old";
    }
}
