using DigitalBank.Application.DTOs.UserDevices;
using DigitalBank.Domain.Common;

namespace DigitalBank.Application.Services.UserDevices
{
    public interface IUserDeviceService
    {
        Result<GetUserDeviceDto> RegisterDevice(int userId, RegisterDeviceDto req);
        Result<List<GetUserDeviceDto>> GetMyDevices(int userId);
        Result<string> TrustDevice(int userId, int deviceId);
        Result<string> RemoveDevice(int userId, int deviceId);
    }
}
