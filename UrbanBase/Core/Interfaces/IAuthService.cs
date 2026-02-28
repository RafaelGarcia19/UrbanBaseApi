using UrbanBase.Application.DTOS;

namespace UrbanBase.Core.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
    }
}
