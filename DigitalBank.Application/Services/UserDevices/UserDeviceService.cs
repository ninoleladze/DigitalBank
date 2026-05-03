using DigitalBank.Application.DTOs.UserDevices;
using DigitalBank.Domain.Common;
using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;

namespace DigitalBank.Application.Services.UserDevices
{
    public class UserDeviceService : IUserDeviceService
    {
        private readonly IUserDeviceRepository _deviceRepo;

        public UserDeviceService(IUserDeviceRepository deviceRepo) => _deviceRepo = deviceRepo;

        public Result<GetUserDeviceDto> RegisterDevice(int userId, RegisterDeviceDto req)
        {
            if (string.IsNullOrWhiteSpace(req.DeviceName))
                return Result<GetUserDeviceDto>.BadRequest("Device name is required.");

            var device = new UserDevice
            {
                UserId = userId,
                DeviceName = req.DeviceName,
                DeviceType = req.DeviceType,
                IpAddress = req.IpAddress,
                LastLoginAt = DateTime.UtcNow
            };

            _deviceRepo.Add(device);
            _deviceRepo.SaveChanges();

            return Result<GetUserDeviceDto>.Created(MapToDto(device));
        }

        public Result<List<GetUserDeviceDto>> GetMyDevices(int userId)
        {
            var devices = _deviceRepo.GetByUserId(userId)
                .Select(MapToDto)
                .ToList();

            return Result<List<GetUserDeviceDto>>.Ok(devices);
        }

        public Result<string> TrustDevice(int userId, int deviceId)
        {
            var device = _deviceRepo.GetById(deviceId);

            if (device == null || device.IsDeleted)
                return Result<string>.NotFound("Device not found.");

            if (device.UserId != userId)
                return Result<string>.Forbidden("This is not your device.");

            if (device.IsTrusted)
                return Result<string>.BadRequest("Device is already trusted.");

            device.IsTrusted = true;
            device.UpdatedAt = DateTime.UtcNow;

            _deviceRepo.SaveChanges();

            return Result<string>.Ok("Device marked as trusted.");
        }

        public Result<string> RemoveDevice(int userId, int deviceId)
        {
            var device = _deviceRepo.GetById(deviceId);

            if (device == null || device.IsDeleted)
                return Result<string>.NotFound("Device not found.");

            if (device.UserId != userId)
                return Result<string>.Forbidden("This is not your device.");

            device.IsDeleted = true;
            device.UpdatedAt = DateTime.UtcNow;

            _deviceRepo.SaveChanges();

            return Result<string>.Ok("Device removed.");
        }

        private static GetUserDeviceDto MapToDto(UserDevice d) => new()
        {
            Id = d.Id,
            DeviceName = d.DeviceName,
            DeviceType = d.DeviceType.ToString(),
            IpAddress = d.IpAddress,
            IsTrusted = d.IsTrusted,
            LastLoginAt = d.LastLoginAt
        };
    }
}
