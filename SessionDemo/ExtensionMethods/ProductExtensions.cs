using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionDemo.ExtensionMethods
{
    internal static class ProductExtensions
    {
        public static decimal ApplyDiscount(this Product product, decimal percentage)
        {
            return product.Price * (1 - percentage / 100);
        }

        public static decimal ApplyTax(this Product product, decimal percentage)
        {
            return product.Price * (1 + percentage / 100);
        }
    }
}
