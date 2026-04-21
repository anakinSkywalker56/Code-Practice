namespace MauiPractical;

public partial class ResultPage : ContentPage {
	public ResultPage(string name) { 
	 	InitializeComponent();

		if (name == "Admin") {
			ResultLabel.Text = "Wecum Admin";
		} else {
			ResultLabel.Text = "Hello, " + name;
		}
	}
}