using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Web;
using Task.Models;

namespace Task.Services
{
    public class UserService
    {
        private static List<Models.UserModel> _users = new List<Models.UserModel>();
        private static int _currentId = 1;

        public void addUser(Models.UserModel user)
        {
            user.id = _currentId++;
            _users.Add(user);
        }

        public List<Models.UserModel> getAllUsers()
        {
            return _users;
        }

        public Models.UserModel Authenticate(LoginModel login)
        {
            return _users.FirstOrDefault(u => u.email == login.email && u.password == login.password);
        }

        public void updateUser(Models.UserModel updatedUser)
        {
            var user = getUserById(updatedUser.id);
            if (user != null)
            {
                user.email = updatedUser.email;
                user.password = updatedUser.password;
                }
        }

        public Models.UserModel getUserById(int id)
        {
            return _users.FirstOrDefault(u => u.id == id);
        }

        public void deleteUser(int id)
        {
            var user = getUserById(id);
            if (user != null)
            {
                _users.Remove(user);
            }
        }

    }
}