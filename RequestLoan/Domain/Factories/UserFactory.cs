namespace PruebaTecnica.Domain.Factories
{
    public static class UserFactory
    {
        public static User CreateUser(string name, string password, string role = "User")
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty", nameof(name));
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty", nameof(password));

            return new User(name, password, role);
        }
    }
}