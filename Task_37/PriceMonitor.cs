using System;
using System.Collections.Generic;
using System.Text;

namespace Task_37
{
    internal class PriceMonitor<TProduct> where TProduct : Product
    {
        public event Action<TProduct, decimal> PriceChanged;
        public void PriceChange(TProduct product, decimal newPrice)
        {
            decimal oldPrice = product.Price;
            product.Price = newPrice;
            PriceChanged.Invoke(product,oldPrice);
        }
    }
}
