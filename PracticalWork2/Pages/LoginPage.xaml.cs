using System.Text.Json;

namespace PracticalWork2.Pages
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string username = UsernameEntry.Text?.Trim();
            string password = PasswordEntry.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Error", "Please enter username and password", "OK");
            return;
        }

        var users = LoadUsers();
        var user = users.FirstOrDefault(u => u.Username == username && u.Password == password);

        if (user == null)
        {
            await DisplayAlert("Error", "Invalid credentials", "OK");
            return;
        }

        await Navigation.PushAsync(new ConversorPage(user));
    }

private List<User> LoadUsers()
{
    try
    {
        if (File.Exists("users.json"))
        {
            string json = File.ReadAllText("users.json");
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }
    }
    catch
    {
    }
    return new List<User>();
}


        private async void OnForgotPasswordTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PasswordRecoveryPage());
        }

        private async void OnRegisterTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }
    }
}
