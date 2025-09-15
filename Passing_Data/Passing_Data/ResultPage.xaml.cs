using System.Threading.Tasks;

namespace Passing_Data;

public partial class ResultPage : ContentPage
{
	public ResultPage(double first, double second, string operation)
	{
		InitializeComponent();

		lblNumbers.Text = $"The numbers entered are {first} and {second}.";

		if (operation == "Addition")
		{
			lblResult.Text = $"The sum of the numbers is {first + second}";
		}
		else if (operation == "Subtraction")
		{
			lblResult.Text = $"The difference of the numbers is {first - second}";
		}
    }
	private void OnGoBackClicked(object? sender, EventArgs e)
    {
		 Navigation.PopAsync();
	}
}