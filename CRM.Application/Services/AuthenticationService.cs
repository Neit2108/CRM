using CRM.Application.Dtos.Auth;
using CRM.Application.Dtos.User;
using CRM.Application.Interfaces.Auth;
using CRM.Domain.Interfaces;
using CRM.Shared.Results;

namespace CRM.Application.Services
{
    public sealed class AuthenticationService : IAuthenticationService
    {
        private readonly IPasswordService _passwordService;
        private readonly IAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AuthenticationService(
            IPasswordService passwordService,
            IAccountRepository accountRepository,
            IUnitOfWork unitOfWork)
        {
            _passwordService = passwordService;
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
        }

        public Task<Result<AccountDto>> GetCurrentUserAsync(int accountId, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto request, string ipAddress, CancellationToken cancellationToken = default)
        {
            try
            {
                var account = await _accountRepository.GetByUserNameAsync(request.UserName, cancellationToken);

                if (account is null)
                {
                    return Result.Failure<LoginResponseDto>(new Error(
                        "INVALID_CREDENTIALS",
                        "Sai thông tin tài khoản hoặc mật khẩu"));
                }

                var passwordResult = await _passwordService.VerifyPasswordAsync(request.Password, account.PasswordHash);

                if (!passwordResult)
                {
                    return Result.Failure<LoginResponseDto>(new Error(
                        "INVALID_CREDENTIALS",
                        "Sai thông tin tài khoản hoặc mật khẩu"));
                }

                var accountDto = new AccountDto
                {
                    AccountId = account.AccountId,
                    AccountCode = account.AccountCode,
                    AccountName = account.AccountName,
                    AccountDescription = account.AccountDescription,
                    AccountTypeId = account.AccountTypeId,
                    CreateDate = account.CreateDate,
                    EmployeeId = account.EmployeeId,
                    EmployeeCode = account.Employee.EmployeeCode,
                    EmployeeName = account.Employee.EmployeeName,
                    EmployeeEmail = account.Employee.EmployeeEmail,
                    EmployeePhone = account.Employee.EmployeePhone,
                    EmployeeBirthDay = account.Employee.EmployeeBirthDay,
                };

                var loginRespone = new LoginResponseDto
                {
                    AccessToken = Guid.NewGuid().ToString(),
                    RefreshToken = Guid.NewGuid().ToString(),
                    ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                    Account = accountDto
                };

                return Result.Success(loginRespone);
            }
            catch (Exception ex)
            {
                return Result.Failure<LoginResponseDto>(new Error("LOGIN_FAILED", $"Lỗi xảy ra khi đăng nhập : {ex.Message}"));
            }
        }

        public Task<Result> LogoutAsync(string accountId, string refreshToken, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ValidateTokenAsync(string token)
        {
            throw new NotImplementedException();
        }
    }
}
