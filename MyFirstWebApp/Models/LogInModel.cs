using System.ComponentModel.DataAnnotations;

namespace MyFirstWebApp.Models
{
    public class LoginModel
    {
        public string UserName { get; set; }
        public string password { get; set; }
    }

    public class Users
    {
        public int? Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

    }
}
