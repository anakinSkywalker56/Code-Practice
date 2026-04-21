using System.Threading.Tasks;

namespace MauiTest
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object? sender, EventArgs e)
        {
            string input = UserInput.Text;

            if (string.IsNullOrEmpty(input)) {
                await DisplayAlert("Error", "Please enter YO NAME", "Cancel");
                return;
            } 

            await Navigation.PushAsync(new NewPage1(input));
        }
    }
}
