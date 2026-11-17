using PC.Models.Interfaces;

namespace PC.Models
{
    public class User : IUser
    {
        private string _username;
        private string _password;
        private int _accessLevel;

        public string Username
        {
            get => _username;
            set => _username = value;
        }

        public string Password
        {
            get => _password;
            set => _password = value;
        }

        public int AccessLevel
        {
            get => _accessLevel;
            set => _accessLevel = value;
        }
    }
}