namespace Personal_Blog_Api1.Models.Entity
{
    public class UserCredentialsEntity
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
