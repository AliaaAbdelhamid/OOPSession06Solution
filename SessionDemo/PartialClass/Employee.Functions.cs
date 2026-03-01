using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionDemo.PartialClass
{
    internal partial class Employee
    {
        public void DisplayInfo()
        {
            Console.WriteLine($"  Employee: {Name}, Dept: {Department}");
        }

    }
}
