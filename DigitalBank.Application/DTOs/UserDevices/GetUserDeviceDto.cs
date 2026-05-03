namespace DigitalBank.Application.DTOs.UserDevices
{
    public class GetUserDeviceDto
    {
        public int Id { get; set; }
        public string DeviceName { get; set; }
        public string DeviceType { get; set; }
        public string? IpAddress { get; set; }
        public bool IsTrusted { get; set; }
        public DateTime LastLoginAt { get; set; }
    }
}
