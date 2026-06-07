//using Microsoft.EntityFrameworkCore;
//using ClothBazar1.Entities;

//using System;
//using System.Collections.Generic;
//using System.Data.Common;
//using System.Text;

//namespace ClothBazar1.Database
//{
//    public class CBContext: DbContext
//    {
//        public DbSet<Product> Products { get; set; }
//        public  DbSet<Category> Catetgories { get; set; }
//    }
//}

using Microsoft.EntityFrameworkCore;
using ClothBazar1.Entities;

namespace ClothBazar1.Database
{
    public class CBContext : DbContext
    {
        public CBContext()
        {
        }

        public CBContext(DbContextOptions<CBContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}