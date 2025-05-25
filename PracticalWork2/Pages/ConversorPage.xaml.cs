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
            _user = user;
        }

        private void OnButtonClicked(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                var text = btn.Text;

                if ("0123456789ABCDEF-".Contains(text))
                {
                    InputEntry.Text += text;
                }
                else if (text == "AC")
                {
                    InputEntry.Text = string.Empty;
                    ResultLabel.Text = string.Empty;
                }
                else
                {
                    PerformConversion(text);
                }
            }
        }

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
                SaveUser(_user);
            }
            catch
            {
                DisplayAlert("Invalid Input", "Input is not valid for this conversion.", "OK");
                InputEntry.Text = string.Empty;
                ResultLabel.Text = string.Empty;
            }
        }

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

