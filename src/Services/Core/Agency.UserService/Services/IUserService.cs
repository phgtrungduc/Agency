using Agency.Shared.Contracts.DTOs;
using Agency.Shared.Contracts.Common;

namespace Agency.UserService.Services;

public interface IUserService
{
    Task<BaseResponse<LoginResponse>> LoginAsync(LoginRequest request);
    Task<BaseResponse<UserDto>> CreateUserAsync(CreateUserRequest request);
    Task<PagedResponse<UserDto>> GetUsersAsync(Guid agencyId, int page, int pageSize);
    Task<BaseResponse<UserDto>> GetUserAsync(Guid userId, Guid agencyId);
    Task<BaseResponse<UserDto>> UpdateUserAsync(Guid userId, UpdateUserRequest request, Guid agencyId);
    Task<BaseResponse> DeleteUserAsync(Guid userId, Guid agencyId);
}
