using System.Text.RegularExpressions;
using System.Text.Json;

namespace PracticalWork2.Pages
{
    public partial class RegisterPage : ContentPage
    {
        private const string UserFileName = "users.json";

        public RegisterPage()
        {
            InitializeComponent();
        }

        private async void OnPrivacyPolicyTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Privacy Policy", "Here are the terms of the privacy policy...", "OK");
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            string name = NameEntry.Text?.Trim();
            string username = UsernameEntry.Text?.Trim();
            string email = EmailEntry.Text?.Trim();
            string password = PasswordEntry.Text;
            string confirmPassword = ConfirmPasswordEntry.Text;
            bool agreedToPolicy = PolicyCheckBox.IsChecked;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                await DisplayAlert("Error", "Please fill all fields.", "OK");
                return;
            }

            if (name == username)
            {
                await DisplayAlert("Error", "Name and Username must be different.", "OK");
                return;
            }

            if (!IsValidEmail(email))
            {
                await DisplayAlert("Error", "Invalid email format.", "OK");
                return;
            }

            if (!ValidatePassword(password))
            {
                await DisplayAlert("Error", "Password must be at least 8 characters, and include uppercase, lowercase, number and special symbol.", "OK");
                return;
            }

            if (password != confirmPassword)
            {
                await DisplayAlert("Error", "Passwords do not match.", "OK");
                return;
            }

            if (!agreedToPolicy)
            {
                await DisplayAlert("Error", "You must agree to the privacy policy.", "OK");
                return;
            }

            var users = LoadUsers();

            if (users.Exists(u => u.Username == username))
            {
                await DisplayAlert("Error", "Username already exists.", "OK");
                return;
            }

            if (users.Exists(u => u.Email == email))
            {
                await DisplayAlert("Error", "Email already registered.", "OK");
                return;
            }

            var newUser = new User
            {
                Name = name,
                Username = username,
                Email = email,
                Password = password,
                OperationsCount = 0
            };

            users.Add(newUser);

            SaveUsers(users);

            await DisplayAlert("Success", "Registration successful! You can now login.", "OK");

            await Navigation.PopAsync();
        }

        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private bool ValidatePassword(string password)
        {
            if (password.Length < 8)
                return false;

            if (!Regex.IsMatch(password, @"[A-Z]"))
                return false;

            if (!Regex.IsMatch(password, @"[a-z]"))
                return false;

            if (!Regex.IsMatch(password, @"[0-9]"))
                return false;

            if (!Regex.IsMatch(password, @"[\W_]"))
                return false;

            return true;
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

        private void SaveUsers(List<User> users)
        {
            string json = JsonSerializer.Serialize(users);
            File.WriteAllText(UserFileName, json);
        }
    }

    public class User
    {
        public string Name { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int OperationsCount { get; set; }
    }
}
