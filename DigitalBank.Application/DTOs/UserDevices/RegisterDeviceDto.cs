using DigitalBank.Domain.Enums;

namespace DigitalBank.Application.DTOs.UserDevices
{
    public class RegisterDeviceDto
    {
        public string DeviceName { get; set; }
        public DeviceType DeviceType { get; set; }
        public string? IpAddress { get; set; }
    }
}
