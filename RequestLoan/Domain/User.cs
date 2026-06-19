namespace PruebaTecnica.Domain
{
    public class User
    {
        public long Id { get; private set; }
        public string Name { get; private set; }
        public string Password { get; private set; }
        public string Role { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private User() { }

        internal User(string name, string password, string role)
        {
            Name = name;
            Password = password;
            Role = role;
            CreatedAt = DateTime.UtcNow;
        }

        public static User CreateUser(string name, string password, string role)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty", nameof(name));
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty", nameof(password));

            return new User(name, password, role);
        }
    }
}
