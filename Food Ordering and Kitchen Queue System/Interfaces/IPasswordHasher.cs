namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string storedHash);
    }
}
