using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionDemo.PartialClass
{
    public partial class Order
    {
        public int Id { get; set; }
        public string Product { get; set; }
        public decimal Amount { get; set; }

        // Partial method declaration — no body, just signature
        partial void OnOrderCreated();

        public Order(int id, string product, decimal amount)
        {
            Id = id;
            Product = product;
            Amount = amount;

            // This call is safe even if OnOrderCreated has no implementation
            OnOrderCreated();
        }

        public override string ToString() => $"Order #{Id}: {Product} - {Amount:C}";
    }
}
