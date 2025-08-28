using TBS.API;

namespace TBS.Logic
{
    public interface ILoginService
    {
        Task<UserLoginResponse> Validate(UserLoginRequest login);
        Task<UserLoginResponse> GenerateToken(UserLoginRequest request);
        Task<UserLoginResponse> RefreshToken();
    }
}
