using System;
using System.Collections.Generic;
using System.Text;

namespace _07_C_Exception_Home_Work
{
    class Account
    {
        private string email;
        private string password;

        public string Email
        {
            get => email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException("Email", "Email cannot be empty");

                if (!value.Contains('@'))
                    throw new FormatException("Email must contain '@'");

                if (value.IndexOf('@') == 0)
                    throw new FormatException("Email cannot start with '@'");

                if (value.LastIndexOf('@') == value.Length - 1)
                    throw new FormatException("Email cannot end with '@'");

                if (value.Length < 4 || value.Length > 50)
                    throw new ArgumentOutOfRangeException("Email", "Email must be between 4 and 50 characters long");

                if (!value.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '@' || c == '.')) // добавив крапку бо як адрес без неї
                    throw new FormatException("Email can contain only letters, digits, '_', '.' ");

                email = value;
            }
        }

        public string Password
        {
            get => password;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException("Password", "Password cannot be empty");

                if (value.Length < 6)
                    throw new ArgumentOutOfRangeException("Password", "The password must be at least 6 characters long");

                if (!value.Any(char.IsLetter) || !value.Any(char.IsDigit))
                    throw new FormatException("The password must contain at least one letter and one number");

                password = value;
            }
        }

        public void InputAccount()
        {
            Console.Write("Enter email: ");
            Email = Console.ReadLine();

            Console.Write("Enter password: ");
            Password = Console.ReadLine();
        }

        public override string ToString()
        {
            return $"Email: {Email}, Password: {Password}";
        }
    }
}
 