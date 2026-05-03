using DigitalBank.Domain.Entities;

namespace DigitalBank.Application.Interfaces
{
    public interface ITokenProvider
    {
        string CreateToken(User user);
    }
}
