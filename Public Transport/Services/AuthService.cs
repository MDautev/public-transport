using BCrypt.Net;
using PublicTransport.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PublicTransport.Services
{
    public class AuthService
    {
        private List<User> _users = new List<User>();

        public void Register(string username, string password, UserRole role)
        {
            // The tag was removed from here
            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            User newUser;

            switch (role)
            {
                case UserRole.Passenger:
                    newUser = new Passenger { Username = username, PasswordHash = hash, Balance = 0 };
                    break;
                case UserRole.Driver:
                    newUser = new Driver { Username = username, PasswordHash = hash };
                    break;
                case UserRole.Controller:
                    newUser = new Controller { Username = username, PasswordHash = hash };
                    break;
                case UserRole.Admin:
                    newUser = new Passenger { Username = username, PasswordHash = hash };
                    newUser.Role = UserRole.Admin;
                    break;
                default:
                    newUser = new Passenger { Username = username, PasswordHash = hash };
                    newUser.Role = role;
                    break;
            }
            _users.Add(newUser);
        }

        public User Login(string username, string password)
        {
            var foundUser = _users.FirstOrDefault(u => u.Username == username);
            if (foundUser == null) return null;

            // The tag was removed from here
            bool isValid = BCrypt.Net.BCrypt.Verify(password, foundUser.PasswordHash);
            return isValid ? foundUser : null;
        }

        public void AddMultipleUsersWithLINQ(IEnumerable<User> newUsers)
        {
            var usersToAdd = newUsers
                .Where(newUser => newUser != null && !_users.Any(existingUser => existingUser.Username == newUser.Username))
                .ToList();

            _users.AddRange(usersToAdd);
        }

        // Метод за ИЗТРИВАНЕ ПО КРИТЕРИЙ за Потребители
        public int DeleteUsersByCriterion(Predicate<User> criterion)
        {
            int removedCount = _users.RemoveAll(criterion);
            return removedCount;
        }
    }
}
