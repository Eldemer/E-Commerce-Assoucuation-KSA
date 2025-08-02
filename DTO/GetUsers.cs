namespace TestAPI.DTO
{
    public class GetUsers
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Country { get; set; }
        public bool Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int Mobile { get; set; }
        public DateTime SignedAt { get; set; }
    }
}
