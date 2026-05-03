using DigitalBank.Domain.Common;

namespace DigitalBank.Domain.Entities
{
    public class UserProfile : BaseEntity
    {
        public int UserId { get; set; }
        public string? DateOfBirth { get; set; }
        public string? NationalId { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? ZipCode { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public bool IsKycVerified { get; set; } = false;
        public DateTime? KycVerifiedAt { get; set; }

        
        public User User { get; set; }
    }
}
