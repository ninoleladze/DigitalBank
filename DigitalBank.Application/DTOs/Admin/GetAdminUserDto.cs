namespace DigitalBank.Application.DTOs.Admin
{
    public class GetAdminUserDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Role { get; set; }
        public bool IsVerified { get; set; }
        public bool IsKycVerified { get; set; }
        public int AccountCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
