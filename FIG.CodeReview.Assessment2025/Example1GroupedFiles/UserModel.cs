// This is a simple User class representing a user entity in the system. This server as a data model.
namespace UserManagement.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        private string PasswordHash { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public string Role { get; set; }

        // a basic constructor for user class.
        public User(string username, string email, string passwordHash, string role)
        {
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            CreatedDate = DateTime.UtcNow;
            IsActive = true;
            Role = role;
        }
    }
}