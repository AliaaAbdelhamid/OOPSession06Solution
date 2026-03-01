using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionDemo.ExtensionMethods
{
    internal static class PrintableExtension
    {
       public static void GetInfo(this IPrintable printable, string text)
        {
            Console.WriteLine(printable.GetType().Name);
            printable.Print(text);
        }
    }
}
