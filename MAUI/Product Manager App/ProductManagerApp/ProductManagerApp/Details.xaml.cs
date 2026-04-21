namespace ProductManagerApp;

public partial class Details : ContentPage
{
	private readonly Product _product;
	private readonly MainPage _mainpage;

    public Details(Product selectedProduct, MainPage mainpage)
	{
		InitializeComponent();

		_product = selectedProduct;
		_mainpage = mainpage;

		NameLabel.Text = $"Name: {selectedProduct.Name}";
		CategoryLabel.Text = $"Category: {selectedProduct.Category}";
    }

	private async void OnDeleteClick(object? sender, EventArgs e)
	{
		bool confirm = await DisplayAlert("Delete Product",
			"Are you sure you want to delete?","Yes","No");

		if (!confirm) { return; }

		_mainpage.RemoveProduct(_product);

		await Navigation.PopAsync();
	}
}