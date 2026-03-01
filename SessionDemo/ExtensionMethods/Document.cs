using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionDemo.ExtensionMethods
{
    internal class Document : IPrintable
    {
        public void Print(string text)
        {
            Console.WriteLine($"Print Document :{text}");
        }
    }
}
