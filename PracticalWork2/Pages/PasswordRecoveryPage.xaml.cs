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

        // Handles the password recovery button click event
        private async void OnRecoverClicked(object sender, EventArgs e)
        {
            string email = EmailEntry.Text?.Trim();

            // Check if email field is empty
            if (string.IsNullOrEmpty(email))
            {
                await DisplayAlert("Error", "Please enter your email.", "OK");
                return;
            }

            // Validate email format
            if (!IsValidEmail(email))
            {
                await DisplayAlert("Error", "Invalid email format.", "OK");
                return;
            }

            // Load users and check if email exists
            var users = LoadUsers();
            var user = users.FirstOrDefault(u => u.Email.Equals(email, System.StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                await DisplayAlert("Error", "Email not found.", "OK");
                return;
            }

            // Display the user's password
            await DisplayAlert("Password Recovery", $"Your password is: {user.Password}", "OK");

            // Return to the previous page
            await Navigation.PopAsync();
        }

        // Validates the email format
        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        // Loads the list of users from the JSON file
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
                // Ignore errors in loading users
            }
            return new List<User>();
        }
    }

}
