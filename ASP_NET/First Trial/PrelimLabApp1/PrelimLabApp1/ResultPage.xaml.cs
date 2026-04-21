namespace PrelimLabApp1;

public partial class ResultPage : ContentPage
{
	public ResultPage(string Grade)
	{
		InitializeComponent();

		int result = Int32.Parse(Grade);
		resultLabel.Text = result >= 75
			? "You Passed"
			: "You Failed";
	}
}