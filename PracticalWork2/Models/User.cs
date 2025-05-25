using PracticalWork2.Models;

namespace PracticalWork2.Models
{
    //Represents a user of the app
    public class User
    {
        public string Name { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int OperationsCount { get; set; } = 0;
    }
}
