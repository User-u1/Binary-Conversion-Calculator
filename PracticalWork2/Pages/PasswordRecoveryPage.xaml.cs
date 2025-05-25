using System.Text.RegularExpressions;
using System.Text.Json;

namespace PracticalWork2.Pages
{
    public partial class PasswordRecoveryPage : ContentPage
    {
        private const string UserFileName = "users.json";

        public PasswordRecoveryPage()
        {
            InitializeComponent();
        }

        private async void OnRecoverClicked(object sender, EventArgs e)
        {
            string email = EmailEntry.Text?.Trim();

            if (string.IsNullOrEmpty(email))
            {
                await DisplayAlert("Error", "Please enter your email.", "OK");
                return;
            }

            if (!IsValidEmail(email))
            {
                await DisplayAlert("Error", "Invalid email format.", "OK");
                return;
            }

            var users = LoadUsers();

            var user = users.FirstOrDefault(u => u.Email.Equals(email, System.StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                await DisplayAlert("Error", "Email not found.", "OK");
                return;
            }

            await DisplayAlert("Password Recovery", $"Your password is: {user.Password}", "OK");

            await Navigation.PopAsync();
        }

        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private List<User> LoadUsers()
        {
            try
            {
                if (File.Exists(UserFileName))
                {
                    string json = File.ReadAllText(UserFileName);
                    return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
                }
            }
            catch
            {
            }
            return new List<User>();
        }
    }

}
