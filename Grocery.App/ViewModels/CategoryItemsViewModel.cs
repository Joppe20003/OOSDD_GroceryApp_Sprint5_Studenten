using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Grocery.App.ViewModels
{

    [QueryProperty(nameof(Category), nameof(Category))]
    public partial class CategoryItemsViewModel : BaseViewModel
    {
        private readonly IProductCategoryService _productCategoryRepository;
        private readonly IProductService _productService;
        private string _searchText = "";

        public ObservableCollection<Product> MyCategoryProducts { get; set; } = [];
        public ObservableCollection<Product> MyAvailableProducts { get; set; } = [];

        [ObservableProperty]
        private Category category = new(0, "None");

        public CategoryItemsViewModel(IProductCategoryService productCategoryRepository, IProductService productService)
        {
            _productCategoryRepository = productCategoryRepository;
            _productService = productService;
        }

        [RelayCommand]
        public async Task AddProductToCategory(Product product)
        {
            if (product == null)
                return;

            _productCategoryRepository.Add(category, product);

            MyCategoryProducts.Add(product);
            MyAvailableProducts.Remove(product);
        }

        [RelayCommand]
        public async Task PerformSearch(string searchText)
        {
            _searchText = searchText;

            LoadAvailableProducts();
        }

        partial void OnCategoryChanged(Category value)
        {
            LoadProductCategoriesByCategory(value);
            LoadAvailableProducts();
        }

        public void LoadProductCategoriesByCategory(Category category)
        {

            MyCategoryProducts.Clear();

            foreach(ProductCategory productCategory in _productCategoryRepository.GetAllOnCategoryListId(category.Id))
            {
                Product product = _productService.Get(productCategory.ProductId);

                MyCategoryProducts.Add(product);
            }
        }

        public void LoadAvailableProducts()
        {
            MyAvailableProducts.Clear();

            foreach (Product product in _productService.GetAll())
            {
                if (!MyCategoryProducts.Any(p => p.Id == product.Id) && product.Name.ToLower().Contains(_searchText))
                {
                    MyAvailableProducts.Add(product);
                }
            }
        }
    }
}