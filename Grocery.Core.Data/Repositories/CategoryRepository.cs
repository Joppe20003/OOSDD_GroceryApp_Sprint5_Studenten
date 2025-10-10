using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Models;

namespace Grocery.Core.Data.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly List<Category> categories;
        public CategoryRepository()
        {
            categories = [
                new Category(1, "Groente"),
                new Category(2, "Bakkerij"),
                new Category(3, "Zuivel")
            ];
        }

        public Category Add(Category item)
        {
            int newId = categories.Max(g => g.Id) + 1;
            item.Id = newId;
            categories.Add(item);
            return Get(item.Id);
        }

        public Category? Get(int? id)
        {
            Category? category = categories.FirstOrDefault(c => c.Id == id);
            return category;
        }

        public List<Category> GetAll()
        {
            return categories;
        }
    }
}
