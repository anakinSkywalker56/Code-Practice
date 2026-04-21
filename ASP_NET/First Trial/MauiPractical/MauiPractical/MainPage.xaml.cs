namespace MauiPractical
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnGoClicked(object? sender, EventArgs e)
        {
            string name = Name.Text;

            if (string.IsNullOrEmpty(name)) {
                await DisplayAlert("Error", "Please Enter Proper Name", "Cancel");
                return;
            }
            await Navigation.PushAsync(new ResultPage(name));
        }
    }
}
