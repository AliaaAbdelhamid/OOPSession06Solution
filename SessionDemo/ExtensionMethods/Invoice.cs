using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionDemo.ExtensionMethods
{
    internal class Invoice : IPrintable
    {
        public void Print(string text)
        {
            Console.WriteLine($"Print Invoice :{text}");
        }
      public void GetInfo(string text)
        {
            Console.WriteLine("Invoice Class");
            Print(text);
        }
    }
}
