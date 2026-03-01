using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionDemo.AbstractClass.Animals
{
    internal static class AnimalExtension
    {
        public static void GetAnimalType (this Animal animal)
        {
            Console.WriteLine(animal.GetType().Name);
        }
    }
}
