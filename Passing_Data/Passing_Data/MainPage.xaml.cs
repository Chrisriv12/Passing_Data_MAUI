

namespace Passing_Data;

public partial class MainPage : ContentPage
{

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnAdditionClicked(object? sender, EventArgs e)
    {

        if (string.IsNullOrWhiteSpace(txtFirst.Text) || string.IsNullOrWhiteSpace(txtSecond.Text))
        {
            lblMessage.Text = "Please enter values for both fields to get the sum";
            return;
        }
        if (double.TryParse(txtFirst.Text, out double first) &&
            double.TryParse(txtSecond.Text, out double second))
        {
            Navigation.PushAsync(new ResultPage(first, second, "Addition"));
        }
        else
        {
            lblMessage.Text = "Please enter valid numbers";
        }
    }

    private void OnSubtractionClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtFirst.Text) || string.IsNullOrWhiteSpace(txtSecond.Text))
        {
            lblMessage.Text = "Please enter values for both fields to get the difference";
            return;
        }
        if (double.TryParse(txtFirst.Text, out double first) &&
            double.TryParse(txtSecond.Text, out double second))
        {
             Navigation.PushAsync(new ResultPage(first, second, "Subtraction"));
        }
        else
        {
            lblMessage.Text = "Please enter valid numbers";
        }
    }
}
