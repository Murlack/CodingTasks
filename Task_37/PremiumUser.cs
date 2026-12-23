using System;
using System.Collections.Generic;
using System.Text;

namespace Task_37
{
    internal class PremiumUser : User
    {
        public PremiumUser(string name) : base(name){}

        public override void PriceChange(Product product, decimal oldPrice)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"PremiumUser: {Name}; product: {product.Name}; oldPrice: {oldPrice};");
            Console.ResetColor();
        }
    }
}
