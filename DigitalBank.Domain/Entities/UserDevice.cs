using DigitalBank.Domain.Common;
using DigitalBank.Domain.Enums;

namespace DigitalBank.Domain.Entities
{
    public class UserDevice : BaseEntity
    {
        public int UserId { get; set; }
        public string DeviceName { get; set; }
        public DeviceType DeviceType { get; set; }
        public string? IpAddress { get; set; }
        public bool IsTrusted { get; set; } = false;
        public DateTime LastLoginAt { get; set; } = DateTime.UtcNow;

        
        public User User { get; set; }
    }
}
