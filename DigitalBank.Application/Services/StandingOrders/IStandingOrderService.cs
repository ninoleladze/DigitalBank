using DigitalBank.Application.DTOs.StandingOrders;
using DigitalBank.Domain.Common;

namespace DigitalBank.Application.Services.StandingOrders
{
    public interface IStandingOrderService
    {
        Result<GetStandingOrderDto> Create(int userId, CreateStandingOrderDto req);
        Result<List<GetStandingOrderDto>> GetMyStandingOrders(int userId);
        Result<GetStandingOrderDto> GetById(int userId, int id);
        Result<string> Cancel(int userId, int id);
    }
}
