using DigitalBank.Application.DTOs.Auth;
using DigitalBank.Application.Interfaces;
using DigitalBank.Domain.Common;
using DigitalBank.Domain.Entities;
using DigitalBank.Domain.Repositories;

namespace DigitalBank.Application.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly ITokenProvider _tokenProvider;
        private readonly IEmailService _emailService;

        public AuthService(IUserRepository userRepo, ITokenProvider tokenProvider, IEmailService emailService)
        {
            _userRepo = userRepo;
            _tokenProvider = tokenProvider;
            _emailService = emailService;
        }

        public Result<string> Register(RegisterDto req)
        {
            if (string.IsNullOrWhiteSpace(req.FirstName))
                return Result<string>.BadRequest("First name is required.");

            if (string.IsNullOrWhiteSpace(req.LastName))
                return Result<string>.BadRequest("Last name is required.");

            if (string.IsNullOrWhiteSpace(req.Email))
                return Result<string>.BadRequest("Email is required.");

            if (string.IsNullOrWhiteSpace(req.Password))
                return Result<string>.BadRequest("Password is required.");

            if (_userRepo.EmailExists(req.Email))
                return Result<string>.Conflict("Email is already in use.");

            var code = new Random().Next(100_000, 999_999).ToString();

            var user = new User
            {
                FirstName = req.FirstName,
                LastName = req.LastName,
                Email = req.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(req.Password),
                PhoneNumber = req.PhoneNumber ?? string.Empty,
                IsVerified = false,
                VerificationCode = code
            };

            _userRepo.Add(user);
            _userRepo.SaveChanges();

            _emailService.SendEmail(
                "Verify your DigitalBank account",
                EmailTemplates.VerificationEmail(req.FirstName, code),
                user.Email);

            return Result<string>.Created("Verification email sent. Please check your inbox.");
        }

        public Result<string> Login(LoginDto req)
        {
            var user = _userRepo.GetByEmail(req.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.Password))
                return Result<string>.BadRequest("Invalid credentials.");

            if (!user.IsVerified)
                return Result<string>.BadRequest("Please verify your email before logging in.");

            return Result<string>.Ok(_tokenProvider.CreateToken(user));
        }

        public Result<string> VerifyEmail(VerifyEmailDto req)
        {
            var user = _userRepo.GetByEmail(req.Email);

            if (user == null)
                return Result<string>.NotFound("User not found.");

            if (user.VerificationCode != req.Code)
                return Result<string>.BadRequest("Verification code is incorrect.");

            user.IsVerified = true;
            user.VerificationCode = null;
            user.UpdatedAt = DateTime.UtcNow;

            _userRepo.SaveChanges();

            return Result<string>.Ok(_tokenProvider.CreateToken(user));
        }

        public Result<string> ForgotPassword(string email)
        {
            var user = _userRepo.GetByEmail(email);

            if (user == null)
                return Result<string>.NotFound("User not found.");

            user.PasswordResetCode = new Random().Next(100_000, 999_999).ToString();
            user.PasswordResetExpiresAt = DateTime.UtcNow.AddMinutes(15);
            user.UpdatedAt = DateTime.UtcNow;

            _userRepo.SaveChanges();

            _emailService.SendEmail(
                "Reset your DigitalBank password",
                EmailTemplates.PasswordResetEmail(user.FirstName, user.PasswordResetCode!),
                user.Email);

            return Result<string>.Ok("Reset code sent to your email.");
        }

        public Result<string> ResetPassword(ResetPasswordDto req)
        {
            var user = _userRepo.GetByEmail(req.Email);

            if (user == null)
                return Result<string>.NotFound("User not found.");

            if (user.PasswordResetCode != req.Code)
                return Result<string>.BadRequest("Reset code is incorrect.");

            if (user.PasswordResetExpiresAt < DateTime.UtcNow)
                return Result<string>.BadRequest("Reset code has expired.");

            user.Password = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
            user.PasswordResetCode = null;
            user.PasswordResetExpiresAt = null;
            user.UpdatedAt = DateTime.UtcNow;

            _userRepo.SaveChanges();

            return Result<string>.Ok("Password reset successfully.");
        }

        public Result<string> ChangePassword(int userId, ChangePasswordDto req)
        {
            var user = _userRepo.GetById(userId);

            if (user == null)
                return Result<string>.NotFound("User not found.");

            if (!BCrypt.Net.BCrypt.Verify(req.CurrentPassword, user.Password))
                return Result<string>.BadRequest("Current password is incorrect.");

            user.Password = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            _userRepo.SaveChanges();

            return Result<string>.Ok("Password changed successfully.");
        }
    }
}
