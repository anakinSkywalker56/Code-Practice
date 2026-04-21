using System.Threading.Tasks;

namespace PrelimLabApp1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnButtonClicked(object? sender, EventArgs e)
        {
            string Grade = GradeEntry.Text;
            if (Grade == null) {

                await DisplayAlert("Alert","Please Enter Your Grade", "OK");
                return;
            }
            else {
                await Navigation.PushAsync(new ResultPage(Grade));
            }
        }
    }
}
