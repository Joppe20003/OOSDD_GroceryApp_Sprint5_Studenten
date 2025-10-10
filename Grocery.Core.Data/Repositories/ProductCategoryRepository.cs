using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grocery.Core.Data.Repositories
{
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly List<ProductCategory> productsCategories;
        public ProductCategoryRepository()
        {
            productsCategories = [
                new ProductCategory(1, "Zuivel", 1, 3),
                new ProductCategory(2, "Zuivel", 2, 3),
                new ProductCategory(3, "Brood", 3, 2),
            ];
        }

        public ProductCategory Add(Category category, Product product)
        {
            int newId = productsCategories.Max(g => g.Id) + 1;

            ProductCategory productCategory = new ProductCategory(newId, category.Name, product.Id, category.Id);

            productsCategories.Add(productCategory);
            return Get(productCategory.Id);
        }

        public ProductCategory? Get(int? id)
        {
            return productsCategories.FirstOrDefault(g => g.Id == id);
        }

        public List<ProductCategory> GetAll()
        {
            return productsCategories;
        }

        public List<ProductCategory> GetAllOnCategoryListId(int categoryId)
        {
            return productsCategories.Where(pc => pc.CategoryId == categoryId).ToList();
        }
    }
}
