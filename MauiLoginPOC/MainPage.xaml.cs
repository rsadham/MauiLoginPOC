namespace MauiLoginPOC;

public partial class MainPage : ContentPage
{

	public MainPage()
	{
		InitializeComponent();
	}

	private void OnLoginClicked(object sender, EventArgs e)
	{

		var userName = userNameEntry.Text;
		var password = passwordEntry.Text;

		if (userName == "admin" && password == "1234")
		{
			messageLabel.Text = $"Welcome, {userName}, Successfully logged in!";
			messageLabel.TextColor = Colors.Green;
		}
		else
		{
			messageLabel.Text = "Invalid username or password. Please try again.";
			messageLabel.TextColor = Colors.Red;

		}

	}
}

