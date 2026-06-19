namespace PruebaTecnica.Domain
{
    public class User
    {
        public long Id { get; private set; }
        public string Name { get; private set; }
        public string Password { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private User() { }

        internal User(string name, string password)
        {
            Name = name;
            Password = password;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
