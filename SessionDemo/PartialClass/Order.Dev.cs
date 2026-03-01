using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionDemo.PartialClass
{
    public partial class Order
    {
         partial void OnOrderCreated()
        {
            Console.WriteLine($"Order #{Id} created at {DateTime.Now:T}");
        }
    }
}
