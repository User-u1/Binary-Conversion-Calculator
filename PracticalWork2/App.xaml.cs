namespace PracticalWork2;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		MainPage = new NavigationPage(new Pages.LoginPage()); // Set the main page to the LoginPage
	}
}
