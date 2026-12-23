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
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"PremiumUser: {Name}; product: {product.Name}; newPrice: {product.Price}; oldPrice: {oldPrice};");
            Console.ResetColor();
        }
    }
}
