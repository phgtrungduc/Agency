using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Agency.Shared.Domain.Data;
using Agency.Shared.Domain.Entities;
using Agency.Shared.Contracts.Common;
using Agency.Shared.EventBus.Abstractions;
using Agency.InventoryService.DTOs;

namespace Agency.InventoryService.Services;

public class InventoryManagementService : IInventoryManagementService
{
    private readonly AgencyDbContext _context;
    private readonly IMapper _mapper;
    private readonly IEventBus _eventBus;
    private readonly ILogger<InventoryManagementService> _logger;

    public InventoryManagementService(
        AgencyDbContext context,
        IMapper mapper,
        IEventBus eventBus,
        ILogger<InventoryManagementService> logger)
    {
        _context = context;
        _mapper = mapper;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<PagedResponse<InventoryDto>> GetInventoryAsync(Guid agencyId, int page, int pageSize, string? domain = null, string? status = null, string? search = null)
    {
        var query = _context.Inventories
            .Where(i => i.AgencyId == agencyId);

        // Apply filters
        if (!string.IsNullOrEmpty(domain))
            query = query.Where(i => i.Domain == domain);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(i => i.Status == status);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(i => i.Type.Contains(search) || 
                                   (i.Metadata != null && i.Metadata.Contains(search)));

        query = query.OrderByDescending(i => i.CreatedAt);

        var totalRecords = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var itemDtos = _mapper.Map<List<InventoryDto>>(items);

        return PagedResponse<InventoryDto>.SuccessResult(itemDtos, page, pageSize, totalRecords);
    }

    public async Task<BaseResponse<InventoryDto>> GetInventoryItemAsync(Guid itemId, Guid agencyId)
    {
        var item = await _context.Inventories
            .FirstOrDefaultAsync(i => i.Id == itemId && i.AgencyId == agencyId);

        if (item == null)
        {
            return BaseResponse<InventoryDto>.ErrorResult("Inventory item not found");
        }

        var itemDto = _mapper.Map<InventoryDto>(item);
        return BaseResponse<InventoryDto>.SuccessResult(itemDto);
    }

    public async Task<BaseResponse<InventoryDto>> CreateInventoryItemAsync(CreateInventoryRequest request)
    {
        // Verify agency exists
        var agency = await _context.Agencies.FindAsync(request.AgencyId);
        if (agency == null)
        {
            return BaseResponse<InventoryDto>.ErrorResult("Agency not found");
        }

        var inventoryItem = new InventoryEntity
        {
            AgencyId = request.AgencyId,
            Type = request.Type,
            Metadata = request.Metadata,
            Status = request.Status,
            PostedBy = request.PostedBy,
            Domain = request.Domain,
            IsDeleted = false
        };

        _context.Inventories.Add(inventoryItem);
        await _context.SaveChangesAsync();

        var itemDto = _mapper.Map<InventoryDto>(inventoryItem);
        _logger.LogInformation("Inventory item {ItemId} created successfully for agency {AgencyId}", inventoryItem.Id, request.AgencyId);

        return BaseResponse<InventoryDto>.SuccessResult(itemDto, "Inventory item created successfully");
    }

    public async Task<BaseResponse<InventoryDto>> UpdateInventoryItemAsync(Guid itemId, UpdateInventoryRequest request, Guid agencyId)
    {
        var item = await _context.Inventories
            .FirstOrDefaultAsync(i => i.Id == itemId && i.AgencyId == agencyId);

        if (item == null)
        {
            return BaseResponse<InventoryDto>.ErrorResult("Inventory item not found");
        }

        // Update fields if provided
        if (!string.IsNullOrEmpty(request.Type))
            item.Type = request.Type;
        
        if (request.Metadata != null)
            item.Metadata = request.Metadata;
        
        if (!string.IsNullOrEmpty(request.Status))
            item.Status = request.Status;
        
        if (!string.IsNullOrEmpty(request.Domain))
            item.Domain = request.Domain;
        
        if (request.IsActive.HasValue)
            item.IsDeleted = !request.IsActive.Value;

        item.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var itemDto = _mapper.Map<InventoryDto>(item);
        _logger.LogInformation("Inventory item {ItemId} updated successfully", itemId);

        return BaseResponse<InventoryDto>.SuccessResult(itemDto, "Inventory item updated successfully");
    }

    public async Task<BaseResponse> DeleteInventoryItemAsync(Guid itemId, Guid agencyId)
    {
        var item = await _context.Inventories
            .FirstOrDefaultAsync(i => i.Id == itemId && i.AgencyId == agencyId);

        if (item == null)
        {
            return BaseResponse.ErrorResult("Inventory item not found");
        }

        // Soft delete
        item.IsDeleted = true;
        item.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Inventory item {ItemId} deactivated successfully", itemId);

        return BaseResponse.SuccessResult("Inventory item deactivated successfully");
    }

    public async Task<PagedResponse<InventoryDto>> SearchInventoryAsync(SearchInventoryRequest request)
    {
        var query = _context.Inventories
            .Where(i => i.AgencyId == request.AgencyId);

        // Apply search filters
        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            query = query.Where(i => i.Type.Contains(request.SearchTerm) || 
                                   (i.Metadata != null && i.Metadata.Contains(request.SearchTerm)));
        }

        if (!string.IsNullOrEmpty(request.Type))
            query = query.Where(i => i.Type == request.Type);

        if (!string.IsNullOrEmpty(request.Status))
            query = query.Where(i => i.Status == request.Status);

        if (!string.IsNullOrEmpty(request.Domain))
            query = query.Where(i => i.Domain == request.Domain);

        query = query.OrderByDescending(i => i.CreatedAt);

        var totalRecords = await query.CountAsync();
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var itemDtos = _mapper.Map<List<InventoryDto>>(items);

        return PagedResponse<InventoryDto>.SuccessResult(itemDtos, request.Page, request.PageSize, totalRecords);
    }
}
