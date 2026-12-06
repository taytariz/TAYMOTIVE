using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class FileUserRepository : IUserRepository
    {
        private readonly FileHandler<User> fileHandler;

        public FileUserRepository(string filePath)
        {
            fileHandler = new FileHandler<User>(filePath);
        }

        public List<User> GetUsers()
        {
            return fileHandler.Read();
        }

        public User? GetUserById(int id)
        {
            return GetUsers().FirstOrDefault(
                user => user.Id == id
            );
        }

        public User? GetUserByUsername(string username)
        {
            return GetUsers().FirstOrDefault(
                user => string.Equals(
                    user.Username,
                    username.Trim(),
                    StringComparison.OrdinalIgnoreCase
                )
            );
        }

        public bool AddUser(User user)
        {
            List<User> users = GetUsers();

            if (users.Any(item => string.Equals(
                item.Username,
                user.Username,
                StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            user.Id = users.Count == 0
                ? 1
                : users.Max(item => item.Id) + 1;

            users.Add(user);

            fileHandler.Save(users);

            return true;
        }

        public bool UpdateUser(User user)
        {
            List<User> users = GetUsers();

            int index = users.FindIndex(
                item => item.Id == user.Id
            );

            if (index < 0)
            {
                return false;
            }

            if (users.Any(item =>
                item.Id != user.Id &&
                string.Equals(
                    item.Username,
                    user.Username,
                    StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            users[index] = user;

            fileHandler.Save(users);

            return true;
        }

        public bool DeleteUser(int id)
        {
            List<User> users = GetUsers();

            User? user = users.FirstOrDefault(
                item => item.Id == id
            );

            if (user == null || user.Role != "User")
            {
                return false;
            }

            users.Remove(user);

            fileHandler.Save(users);

            return true;
        }
    }
}