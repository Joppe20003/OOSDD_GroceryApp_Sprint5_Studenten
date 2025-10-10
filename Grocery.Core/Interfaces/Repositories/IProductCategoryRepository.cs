using Grocery.Core.Models;

namespace Grocery.Core.Interfaces.Repositories
{
    public interface IProductCategoryRepository
    {
        public List<ProductCategory> GetAll();

        public List<ProductCategory> GetAllOnCategoryListId(int categoryId);

        public ProductCategory? Get(int? id);

        public ProductCategory Add(Category category, Product product);
    }
}
