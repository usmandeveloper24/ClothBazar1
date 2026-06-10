using ClothBazar1.Database;
using ClothBazar1.Entities;
using ClothBazar1.Entities.ViewModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ClothBazar.Services
{
    public class ProductService
    {
        private readonly CBContext _context;

        public ProductService(CBContext context)
        {
            _context = context;
        }

        // GET ALL PRODUCTS
        public List<Product> GetProduct(int pageNo = 1, string search = "")
        {
            int pageSize = 5;

            return _context.Products
                .Include(x => x.Category)
                .Where(x => x.Name.Contains(search))
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }
        public int GetProductsCount(string search = "")
        {
            return _context.Products
                .Where(x => x.Name.Contains(search))
                .Count();
        } 
        // GET ALL CATEGORIES
        public List<Category> GetCategories()
        {
            return _context.Categories.ToList();
        }
        public List<Product> GetRelatedProducts(int categoryId, int productId)
        {
            return _context.Products
                .Where(x => x.CategoryId == categoryId && x.ID != productId)
                .Take(4)
                .ToList();
        }
        // ADD PRODUCT
        public void AddProduct(ProductViewModel model)
        {
            string fileName = "";

            if (model.ImageFile != null)
            {
                fileName = Guid.NewGuid() + Path.GetExtension(model.ImageFile.FileName);

                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.ImageFile.CopyTo(stream);
                }
            }

            Product product = new Product
            {
                Name = model.Name,
                Price = model.Price,
                Description = model.Description,
                CategoryId = model.CategoryId,
                ImageURL = "/images/" + fileName
            };

            _context.Products.Add(product);
            _context.SaveChanges();
        }
        public List<Product> GetProducts(List<int> ids)
        {
            return _context.Products
                .Where(x => ids.Contains(x.ID))
                .ToList();
        }
        // GET PRODUCT BY ID
        public Product? GetProductById(int id)
        {
            return _context.Products.FirstOrDefault(x => x.ID == id);
        }

        public ProductViewModel GetProductForEdit(int id)
        {
            var product = _context.Products.FirstOrDefault(x => x.ID == id);

            if (product == null)
                return null;

            return new ProductViewModel
            {
                ID = product.ID,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId
            };
        }

        // UPDATE PRODUCT (FIXED)
        public void UpdateProduct(ProductViewModel model)
        {
            var product = _context.Products.FirstOrDefault(x => x.ID == model.ID);

            if (product != null)
            {
                product.Name = model.Name;
                product.Description = model.Description;
                product.Price = model.Price;
                product.CategoryId = model.CategoryId;

                if (model.ImageFile != null)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(model.ImageFile.FileName);

                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        model.ImageFile.CopyTo(stream);
                    }

                    product.ImageURL = "/images/" + fileName;
                }

                _context.SaveChanges();
            }
        }

        // DELETE BY ID (GET)
        public Product? DeleteProduct(int id)
        {
            return _context.Products.FirstOrDefault(x => x.ID == id);
        }

        // DELETE PRODUCT
        public void DeleteProduct(Product product)
        {
            if (product != null)
            {
                // delete image file
                if (!string.IsNullOrEmpty(product.ImageURL))
                {
                    string oldPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        product.ImageURL.TrimStart('/')
                    );

                    if (File.Exists(oldPath))
                    {
                        File.Delete(oldPath);
                    }
                }

                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }
    }
}
