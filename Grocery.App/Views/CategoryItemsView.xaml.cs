using Grocery.App.ViewModels;

namespace Grocery.App.Views;

public partial class CategoryItemsView : ContentPage
{
    public CategoryItemsView(CategoryItemsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}