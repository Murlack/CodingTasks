using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Task_37
{
    internal class RegularUser : User
    {
        public RegularUser(string name) : base(name) { }

        public override void PriceChange(Product product, decimal oldPrice)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"RegularUser: {Name}; product: {product.Name}; newPrice: {product.Price}; oldPrice: {oldPrice};");
            Console.ResetColor();
        }
    }
}
