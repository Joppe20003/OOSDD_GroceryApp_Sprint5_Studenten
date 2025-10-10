using CommunityToolkit.Mvvm.Input;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.ObjectModel;

namespace Grocery.App.ViewModels
{
    public partial class CategoryViewModel : BaseViewModel
    {
        private readonly ICategoryService _categoryService;
        public ObservableCollection<Category> CategoryList { get; set; }

        public CategoryViewModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;
            CategoryList = [];
            foreach (Category c in _categoryService.GetAll()) CategoryList.Add(c);
        }

        [RelayCommand]
        public async Task SelectCategoryList(Category category)
        {
            Dictionary<string, object> paramater = new() { { nameof(Category), category } };
            await Shell.Current.GoToAsync($"{nameof(Views.CategoryItemsView)}", true, paramater);
        }
    }
}
