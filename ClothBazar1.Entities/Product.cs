using System;
using System.Collections.Generic;
using System.Text;

namespace ClothBazar1.Entities
{
    public class Product:BaseEntity
    {
        //public  Category GetCategory { get; set; }
        public int CategoryId { get; set; }
        public  decimal Price { get; set; }
        public string ImageURL { get; set; }
        public virtual Category Category { get; set; }
    }
}
