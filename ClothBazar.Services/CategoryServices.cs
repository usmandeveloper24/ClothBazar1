using ClothBazar1.Database;
using ClothBazar1.Entities;
using ClothBazar1.Entities.ViewModel;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClothBazar.Services
{
    public class CategoryServices
    {
      
        private readonly CBContext _context;
        public CategoryServices(CBContext context)
        {
            _context=context;
        }

        public List<Category> GetCategory()
        {
            return _context.Categories.ToList();

        }


        public void SaveCategory(Category category)
        {
               _context.Categories.Add(category);
                _context.SaveChanges();
            
        }
        public void AddCategory(CategoryViewModel model)
        {
            string fileName = "";

           if (model.ImageFile != null)
            {
                fileName = Guid.NewGuid() +
                           Path.GetExtension(model.ImageFile.FileName);

                string path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images",
                    fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    model.ImageFile.CopyTo(stream);
                }
            }

            Category category = new Category
            {
                Name = model.Name,
                Description = model.Description,
                ImageURL = "/images/" + fileName
            };

            _context.Categories.Add(category);
            _context.SaveChanges();


}

        public Category? GetCategory(int ID)
        {
            return _context.Categories.Find(ID);
            
        }
        public void UpdateCategory(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();

        }
        public Category? GetRecord(int ID)
        {
            return _context.Categories.Find(ID);

        }
        public void DeleteCategory(int ID)
             
        {
            var category = _context.Categories.Find(ID);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
            

        }


    }
}
