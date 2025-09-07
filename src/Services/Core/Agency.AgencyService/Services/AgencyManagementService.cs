using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Agency.Shared.Domain.Data;
using Agency.Shared.Domain.Entities;
using Agency.Shared.Contracts.Common;
using Agency.Shared.EventBus.Abstractions;
using Agency.AgencyService.DTOs;

namespace Agency.AgencyService.Services;

public class AgencyManagementService : IAgencyManagementService
{
    private readonly AgencyDbContext _context;
    private readonly IMapper _mapper;
    private readonly IEventBus _eventBus;
    private readonly ILogger<AgencyManagementService> _logger;

    public AgencyManagementService(
        AgencyDbContext context,
        IMapper mapper,
        IEventBus eventBus,
        ILogger<AgencyManagementService> logger)
    {
        _context = context;
        _mapper = mapper;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<PagedResponse<AgencyDto>> GetAgenciesAsync(int page, int pageSize)
    {
        var query = _context.Agencies
            .OrderBy(a => a.Name);

        var totalRecords = await query.CountAsync();
        var agencies = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var agencyDtos = _mapper.Map<List<AgencyDto>>(agencies);

        return PagedResponse<AgencyDto>.SuccessResult(agencyDtos, page, pageSize, totalRecords);
    }

    public async Task<BaseResponse<AgencyDto>> GetAgencyAsync(Guid agencyId)
    {
        var agency = await _context.Agencies.FindAsync(agencyId);

        if (agency == null)
        {
            return BaseResponse<AgencyDto>.ErrorResult("Agency not found");
        }

        var agencyDto = _mapper.Map<AgencyDto>(agency);
        return BaseResponse<AgencyDto>.SuccessResult(agencyDto);
    }

    public async Task<BaseResponse<AgencyDto>> CreateAgencyAsync(CreateAgencyRequest request)
    {
        // Check if agency name already exists
        var existingAgency = await _context.Agencies
            .FirstOrDefaultAsync(a => a.Name == request.Name);

        if (existingAgency != null)
        {
            return BaseResponse<AgencyDto>.ErrorResult("Agency name already exists");
        }

        var agency = new AgencyEntity
        {
            Name = request.Name,
            Address = request.Address,
            Phone = request.Phone,
            BusinessDomain = request.BusinessDomain,
            Settings = request.Settings,
            IsActive = true
        };

        _context.Agencies.Add(agency);
        await _context.SaveChangesAsync();

        var agencyDto = _mapper.Map<AgencyDto>(agency);
        _logger.LogInformation("Agency {AgencyName} created successfully with ID {AgencyId}", agency.Name, agency.Id);

        return BaseResponse<AgencyDto>.SuccessResult(agencyDto, "Agency created successfully");
    }

    public async Task<BaseResponse<AgencyDto>> UpdateAgencyAsync(Guid agencyId, UpdateAgencyRequest request)
    {
        var agency = await _context.Agencies.FindAsync(agencyId);

        if (agency == null)
        {
            return BaseResponse<AgencyDto>.ErrorResult("Agency not found");
        }

        // Update fields if provided
        if (!string.IsNullOrEmpty(request.Name))
            agency.Name = request.Name;
        
        if (request.Address != null)
            agency.Address = request.Address;
        
        if (request.Phone != null)
            agency.Phone = request.Phone;
        
        if (request.BusinessDomain != null)
            agency.BusinessDomain = request.BusinessDomain;
        
        if (request.Settings != null)
            agency.Settings = request.Settings;
        
        if (request.IsActive.HasValue)
            agency.IsActive = request.IsActive.Value;

        agency.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var agencyDto = _mapper.Map<AgencyDto>(agency);
        _logger.LogInformation("Agency {AgencyId} updated successfully", agencyId);

        return BaseResponse<AgencyDto>.SuccessResult(agencyDto, "Agency updated successfully");
    }

    public async Task<BaseResponse> DeleteAgencyAsync(Guid agencyId)
    {
        var agency = await _context.Agencies.FindAsync(agencyId);

        if (agency == null)
        {
            return BaseResponse.ErrorResult("Agency not found");
        }

        // Soft delete
        agency.IsActive = false;
        agency.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Agency {AgencyId} deactivated successfully", agencyId);

        return BaseResponse.SuccessResult("Agency deactivated successfully");
    }
}
