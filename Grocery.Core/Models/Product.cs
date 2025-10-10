using CommunityToolkit.Mvvm.ComponentModel;

namespace Grocery.Core.Models
{
    public partial class Product : Model
    {
        [ObservableProperty]
        public int stock;

        [ObservableProperty]
        public double price;

        public DateOnly ShelfLife { get; set; }
        public Product(int id, string name, double price, int stock) : this(id, name, price, stock, default) { }

        public Product(int id, string name, double price, int stock, DateOnly shelfLife) : base(id, name) 
        {
            Price = price;
            Stock = stock;
            ShelfLife = shelfLife;
        }
        public override string? ToString()
        {
            return $"{Name} - {Stock} op voorraad";
        }
    }
}
