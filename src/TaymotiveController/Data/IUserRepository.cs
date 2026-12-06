using System.Collections.Generic;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public interface IUserRepository
    {
        List<User> GetUsers();

        User? GetUserById(int id);

        User? GetUserByUsername(string username);

        bool AddUser(User user);

        bool UpdateUser(User user);

        bool DeleteUser(int id);
    }
}