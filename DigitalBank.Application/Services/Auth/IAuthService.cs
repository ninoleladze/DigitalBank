using DigitalBank.Application.DTOs.Auth;
using DigitalBank.Domain.Common;

namespace DigitalBank.Application.Services.Auth
{
    public interface IAuthService
    {
        Result<string> Register(RegisterDto req);
        Result<string> Login(LoginDto req);
        Result<string> VerifyEmail(VerifyEmailDto req);
        Result<string> ForgotPassword(string email);
        Result<string> ResetPassword(ResetPasswordDto req);
        Result<string> ChangePassword(int userId, ChangePasswordDto req);
    }
}
