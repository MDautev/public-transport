using BCrypt.Net;
using PublicTransportSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace PublicTransportSystem.Services
{
    public class AuthService
    {
        
        private List<User> _users = new List<User>();

        public void Register(string username, string password, UserRole role)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(password);

            if (role == UserRole.Passenger)
            {
                _users.Add(new Passenger
                {
                    Username = username,
                    PasswordHash = hash,
                    Balance = 0
                });
            }
 
        }

        public User Login(string username, string password)
        {
            var foundUser = _users.FirstOrDefault(u => u.Username == username);
            if (foundUser == null) return null;

            bool isValid = BCrypt.Net.BCrypt.Verify(password, foundUser.PasswordHash);
            return isValid ? foundUser : null;
        }
    }
}