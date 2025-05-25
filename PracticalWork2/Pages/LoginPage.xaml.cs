using System.Text.Json;

namespace PracticalWork2.Pages
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        // Handles the login button click event
        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string username = UsernameEntry.Text?.Trim();
            string password = PasswordEntry.Text;

            // Check if username and password are empty
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                await DisplayAlert("Error", "Please enter username and password", "OK");
                return;
            }

            // Load users and checks credentials
            var users = LoadUsers();
            var user = users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user == null)
            {
                await DisplayAlert("Error", "Invalid credentials", "OK");
                return;
            }

            await Navigation.PushAsync(new ConversorPage(user));
        }

        // Loads the list of users from the JSON file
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
                // Ignore errors in loading users
            }
            return new List<User>();
        }

        // Navigates to the password recovery page
        private async void OnForgotPasswordTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PasswordRecoveryPage());
        }

        // Navigates to the registration page
        private async void OnRegisterTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }
    }
}
