namespace MauiTest;

public partial class NewPage1 : ContentPage
{
	public NewPage1(string input)
	{
		InitializeComponent();

		if (input.Equals("Admin")) { 
			Result.Text = "Welcome Admin!";
		} else { Result.Text  = "Welcome " + input; }
	}



}