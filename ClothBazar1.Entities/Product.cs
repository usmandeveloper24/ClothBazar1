using System;
using System.Collections.Generic;
using System.Text;

namespace ClothBazar1.Entities
{
    public class Product:BaseEntity
    {
        public  Category GetCategory { get; set; }
        
        public  double Price { get; set; }
    }
}
