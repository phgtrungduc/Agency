using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Agency.Shared.Domain.Data;
using Agency.Shared.Domain.Entities;
using Agency.Shared.Contracts.DTOs;
using Agency.Shared.Contracts.Common;
using Agency.Shared.Security;
using Agency.Shared.EventBus.Abstractions;
using Agency.Shared.EventBus.Events;
using BCrypt.Net;

namespace Agency.UserService.Services;

public class UserService : IUserService
{
    private readonly AgencyDbContext _context;
    private readonly IMapper _mapper;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IEventBus _eventBus;
    private readonly ILogger<UserService> _logger;

    public UserService(
        AgencyDbContext context,
        IMapper mapper,
        IJwtTokenService jwtTokenService,
        IEventBus eventBus,
        ILogger<UserService> logger)
    {
        _context = context;
        _mapper = mapper;
        _jwtTokenService = jwtTokenService;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<BaseResponse<LoginResponse>> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .Include(u => u.Agency)
            .FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return BaseResponse<LoginResponse>.ErrorResult("Invalid username or password");
        }

        var token = _jwtTokenService.GenerateToken(
            user.Id, 
            user.Username, 
            user.Email, 
            user.Role, 
            user.AgencyId);

        var response = new LoginResponse
        {
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(24),
            User = _mapper.Map<UserDto>(user)
        };

        _logger.LogInformation("User {Username} logged in successfully", user.Username);

        return BaseResponse<LoginResponse>.SuccessResult(response, "Login successful");
    }

    public async Task<BaseResponse<UserDto>> CreateUserAsync(CreateUserRequest request)
    {
        // Check if username or email already exists
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username || u.Email == request.Email);

        if (existingUser != null)
        {
            return BaseResponse<UserDto>.ErrorResult("Username or email already exists");
        }

        // Verify agency exists
        var agency = await _context.Agencies.FindAsync(request.AgencyId);
        if (agency == null)
        {
            return BaseResponse<UserDto>.ErrorResult("Agency not found");
        }

        var user = new UserEntity
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName,
            Phone = request.Phone,
            Role = request.Role,
            AgencyId = request.AgencyId,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Publish event
        var userCreatedEvent = new UserCreatedEvent(
            user.Id, 
            user.Username, 
            user.Email, 
            user.Role, 
            user.AgencyId);
        
        await _eventBus.PublishAsync(userCreatedEvent);

        var userDto = _mapper.Map<UserDto>(user);
        _logger.LogInformation("User {Username} created successfully", user.Username);

        return BaseResponse<UserDto>.SuccessResult(userDto, "User created successfully");
    }

    public async Task<PagedResponse<UserDto>> GetUsersAsync(Guid agencyId, int page, int pageSize)
    {
        var query = _context.Users
            .Where(u => u.AgencyId == agencyId)
            .OrderBy(u => u.Username);

        var totalRecords = await query.CountAsync();
        var users = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var userDtos = _mapper.Map<List<UserDto>>(users);

        return PagedResponse<UserDto>.SuccessResult(userDtos, page, pageSize, totalRecords);
    }

    public async Task<BaseResponse<UserDto>> GetUserAsync(Guid userId, Guid agencyId)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId && u.AgencyId == agencyId);

        if (user == null)
        {
            return BaseResponse<UserDto>.ErrorResult("User not found");
        }

        var userDto = _mapper.Map<UserDto>(user);
        return BaseResponse<UserDto>.SuccessResult(userDto);
    }

    public async Task<BaseResponse<UserDto>> UpdateUserAsync(Guid userId, UpdateUserRequest request, Guid agencyId)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId && u.AgencyId == agencyId);

        if (user == null)
        {
            return BaseResponse<UserDto>.ErrorResult("User not found");
        }

        // Update fields if provided
        if (!string.IsNullOrEmpty(request.FullName))
            user.FullName = request.FullName;
        
        if (!string.IsNullOrEmpty(request.Phone))
            user.Phone = request.Phone;
        
        if (!string.IsNullOrEmpty(request.Role))
            user.Role = request.Role;
        
        if (request.IsActive.HasValue)
            user.IsActive = request.IsActive.Value;

        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Publish event
        var userUpdatedEvent = new UserUpdatedEvent(user.Id)
        {
            FullName = request.FullName,
            Phone = request.Phone,
            Role = request.Role,
            IsActive = request.IsActive
        };
        
        await _eventBus.PublishAsync(userUpdatedEvent);

        var userDto = _mapper.Map<UserDto>(user);
        _logger.LogInformation("User {UserId} updated successfully", userId);

        return BaseResponse<UserDto>.SuccessResult(userDto, "User updated successfully");
    }

    public async Task<BaseResponse> DeleteUserAsync(Guid userId, Guid agencyId)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId && u.AgencyId == agencyId);

        if (user == null)
        {
            return BaseResponse.ErrorResult("User not found");
        }

        // Soft delete
        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Publish event
        var userDeactivatedEvent = new UserDeactivatedEvent(user.Id, user.AgencyId);
        await _eventBus.PublishAsync(userDeactivatedEvent);

        _logger.LogInformation("User {UserId} deactivated successfully", userId);

        return BaseResponse.SuccessResult("User deactivated successfully");
    }
}
