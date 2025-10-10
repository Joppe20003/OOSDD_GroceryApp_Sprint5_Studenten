using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;

namespace Grocery.Core.Services
{
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IProductCategoryRepository _productCategoryRepository;

        public ProductCategoryService(IProductCategoryRepository productCategoryRepository)
        {
            _productCategoryRepository = productCategoryRepository;
        }

        public ProductCategory Add(Category category, Product product)
        {
            return _productCategoryRepository.Add(category, product);
        }

        public ProductCategory? Get(int? id)
        {
            return _productCategoryRepository.Get(id);
        }

        public List<ProductCategory> GetAll()
        {
            return _productCategoryRepository.GetAll();
        }

        public List<ProductCategory> GetAllOnCategoryListId(int categoryId)
        {
            return _productCategoryRepository.GetAllOnCategoryListId(categoryId);
        }
    }
}
