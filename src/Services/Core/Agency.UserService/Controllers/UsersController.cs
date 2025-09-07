using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Agency.Shared.Contracts.DTOs;
using Agency.Shared.Contracts.Common;
using Agency.UserService.Services;

namespace Agency.UserService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<ActionResult<BaseResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
    {
        try
        {
            var result = await _userService.LoginAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for user {Username}", request.Username);
            return BadRequest(BaseResponse<LoginResponse>.ErrorResult("Login failed"));
        }
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<BaseResponse<UserDto>>> CreateUser([FromBody] CreateUserRequest request)
    {
        try
        {
            var agencyId = GetAgencyIdFromClaims();
            if (agencyId == null)
            {
                return BadRequest(BaseResponse<UserDto>.ErrorResult("Agency ID not found"));
            }

            request.AgencyId = agencyId.Value;
            var result = await _userService.CreateUserAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user {Username}", request.Username);
            return BadRequest(BaseResponse<UserDto>.ErrorResult("Failed to create user"));
        }
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<PagedResponse<UserDto>>> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var agencyId = GetAgencyIdFromClaims();
            if (agencyId == null)
            {
                return BadRequest(PagedResponse<UserDto>.ErrorResult("Agency ID not found"));
            }

            var result = await _userService.GetUsersAsync(agencyId.Value, page, pageSize);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting users");
            return BadRequest(PagedResponse<UserDto>.ErrorResult("Failed to get users"));
        }
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<BaseResponse<UserDto>>> GetUser(Guid id)
    {
        try
        {
            var agencyId = GetAgencyIdFromClaims();
            if (agencyId == null)
            {
                return BadRequest(BaseResponse<UserDto>.ErrorResult("Agency ID not found"));
            }

            var result = await _userService.GetUserAsync(id, agencyId.Value);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user {UserId}", id);
            return BadRequest(BaseResponse<UserDto>.ErrorResult("Failed to get user"));
        }
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<BaseResponse<UserDto>>> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
    {
        try
        {
            var agencyId = GetAgencyIdFromClaims();
            if (agencyId == null)
            {
                return BadRequest(BaseResponse<UserDto>.ErrorResult("Agency ID not found"));
            }

            var result = await _userService.UpdateUserAsync(id, request, agencyId.Value);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}", id);
            return BadRequest(BaseResponse<UserDto>.ErrorResult("Failed to update user"));
        }
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<ActionResult<BaseResponse>> DeleteUser(Guid id)
    {
        try
        {
            var agencyId = GetAgencyIdFromClaims();
            if (agencyId == null)
            {
                return BadRequest(BaseResponse.ErrorResult("Agency ID not found"));
            }

            var result = await _userService.DeleteUserAsync(id, agencyId.Value);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {UserId}", id);
            return BadRequest(BaseResponse.ErrorResult("Failed to delete user"));
        }
    }

    private Guid? GetAgencyIdFromClaims()
    {
        var agencyIdClaim = User.FindFirst("agency_id")?.Value ?? 
                           Request.Headers["X-Agency-Id"].FirstOrDefault();
        
        return Guid.TryParse(agencyIdClaim, out var agencyId) ? agencyId : null;
    }
}
