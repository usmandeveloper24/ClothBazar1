using System;
using System.Collections.Generic;
using System.Text;

namespace ClothBazar1.Entities.ViewModel
{
    public class ShopViewModel
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public int CartProductsCount { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
