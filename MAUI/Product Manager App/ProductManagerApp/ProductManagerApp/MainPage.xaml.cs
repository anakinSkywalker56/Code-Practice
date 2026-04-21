using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;

namespace ProductManagerApp
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();
        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }
        public void RemoveProduct(Product product)
        {
            Products.Remove(product);
        }
        private async void SumbitForm(object? sender, EventArgs e)
        {
            // Replaced

            string name = ProductName.Text;
            string category = ProductCategory.Text;

            if(string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(category))
            {
                await DisplayAlert("No Inputs Detected", "Please fill in all fields", "Ok");
                return;
            }

            Products.Add(new Product { Name = name, Category = category });

            ProductName.Text = string.Empty;
            ProductCategory.Text = string.Empty;
        }

        private async void OnProductSelected(object? sender, SelectionChangedEventArgs e)
        {
            // Replaced
            var selected = e.CurrentSelection.FirstOrDefault();

            if (selected is not Product) return;

            Product selectedProduct = (Product)selected;

            await Navigation.PushAsync(new Details(selectedProduct, this));
        }
    }
}
