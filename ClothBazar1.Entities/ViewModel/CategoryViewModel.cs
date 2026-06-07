using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClothBazar1.Entities.ViewModel
{
    public class CategoryViewModel
    {
        public int ID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public IFormFile ImageFile
        {
            get; set;
        }
    }
}
