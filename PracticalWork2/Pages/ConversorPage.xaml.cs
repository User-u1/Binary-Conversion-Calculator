using System.Text.Json;
using PracticalWork2.Operations;

namespace PracticalWork2.Pages
{
    public partial class ConversorPage : ContentPage
    {
        private User _user;

        public ConversorPage(User user)
        {
            InitializeComponent();
            _user = user; // Store the logged-in user for tracking operations
        }

        private void OnButtonClicked(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                var text = btn.Text;

                // Allow only valid hexadecimal characters and operations
                if ("0123456789ABCDEF-".Contains(text))
                {
                    InputEntry.Text += text;
                }
                // Clear input and result 
                else if (text == "AC")
                {
                    InputEntry.Text = string.Empty;
                    ResultLabel.Text = string.Empty;
                }
                // Perform conversion based on the button text
                else
                {
                    PerformConversion(text);
                }
            }
        }

        // Perform conversion based on the button text
        private void PerformConversion(string conversionType)
        {
            var input = InputEntry.Text?.Trim();

            if (string.IsNullOrEmpty(input))
            {
                DisplayAlert("Error", "Please enter a value to convert.", "OK");
                return;
            }

            try
            {
                // Select and perform the conversion
                string result = conversionType switch
                {
                    "BinaryToDecimal" => Converter.BinaryToDecimal(input),
                    "DecimalToBinary" => Converter.DecimalToBinary(input),
                    "DecimalToTwoComplement" => Converter.DecimalToTwoComplement(input),
                    "DecimalToOctal" => Converter.DecimalToOctal(input),
                    "DecimalToHexadecimal" => Converter.DecimalToHexadecimal(input),
                    "TwoComplementToDecimal" => Converter.TwoComplementToDecimal(input),
                    "OctalToDecimal" => Converter.OctalToDecimal(input),
                    "HexadecimalToDecimal" => Converter.HexadecimalToDecimal(input),
                    _ => throw new Exception("Invalid conversion selected.")
                };

                ResultLabel.Text = $"Result: {result}";
                _user.OperationsCount++;
                SaveUser(_user); // Save the updated user data
            }
            catch
            {
                // Handle invalid input or conversion errors
                DisplayAlert("Invalid Input", "Input is not valid for this conversion.", "OK");
                InputEntry.Text = string.Empty;
                ResultLabel.Text = string.Empty;
            }
        }

        // Save the updated user data to the JSON file
        private void SaveUser(User updatedUser)
        {
            var users = LoadUsers();
            var user = users.Find(u => u.Username == updatedUser.Username);
            if (user != null)
            {
                user.OperationsCount = updatedUser.OperationsCount;
                File.WriteAllText("users.json", JsonSerializer.Serialize(users));
            }
        }

        // Load users from the JSON file
        private List<User> LoadUsers()
        {
            if (File.Exists("users.json"))
            {
                var json = File.ReadAllText("users.json");
                return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
            }
            return new List<User>();
        }
    }
}

