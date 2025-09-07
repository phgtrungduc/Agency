using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Agency.Shared.Contracts.Common;
using Agency.InventoryService.Services;
using Agency.InventoryService.DTOs;

namespace Agency.InventoryService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IInventoryManagementService _inventoryService;
    private readonly ILogger<InventoryController> _logger;

    public InventoryController(IInventoryManagementService inventoryService, ILogger<InventoryController> logger)
    {
        _inventoryService = inventoryService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<InventoryDto>>> GetInventory(
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 10,
        [FromQuery] string? domain = null,
        [FromQuery] string? status = null,
        [FromQuery] string? search = null)
    {
        try
        {
            var agencyId = GetAgencyIdFromRequest();
            if (agencyId == null)
            {
                return BadRequest(PagedResponse<InventoryDto>.ErrorResult("Agency ID not found"));
            }

            var result = await _inventoryService.GetInventoryAsync(agencyId.Value, page, pageSize, domain, status, search);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting inventory");
            return BadRequest(PagedResponse<InventoryDto>.ErrorResult("Failed to get inventory"));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BaseResponse<InventoryDto>>> GetInventoryItem(Guid id)
    {
        try
        {
            var agencyId = GetAgencyIdFromRequest();
            if (agencyId == null)
            {
                return BadRequest(BaseResponse<InventoryDto>.ErrorResult("Agency ID not found"));
            }

            var result = await _inventoryService.GetInventoryItemAsync(id, agencyId.Value);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting inventory item {ItemId}", id);
            return BadRequest(BaseResponse<InventoryDto>.ErrorResult("Failed to get inventory item"));
        }
    }

    [HttpPost]
    public async Task<ActionResult<BaseResponse<InventoryDto>>> CreateInventoryItem([FromBody] CreateInventoryRequest request)
    {
        try
        {
            var agencyId = GetAgencyIdFromRequest();
            var userId = GetUserIdFromRequest();
            
            if (agencyId == null || userId == null)
            {
                return BadRequest(BaseResponse<InventoryDto>.ErrorResult("Agency ID or User ID not found"));
            }

            request.AgencyId = agencyId.Value;
            request.PostedBy = userId.Value;

            var result = await _inventoryService.CreateInventoryItemAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating inventory item");
            return BadRequest(BaseResponse<InventoryDto>.ErrorResult("Failed to create inventory item"));
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BaseResponse<InventoryDto>>> UpdateInventoryItem(Guid id, [FromBody] UpdateInventoryRequest request)
    {
        try
        {
            var agencyId = GetAgencyIdFromRequest();
            if (agencyId == null)
            {
                return BadRequest(BaseResponse<InventoryDto>.ErrorResult("Agency ID not found"));
            }

            var result = await _inventoryService.UpdateInventoryItemAsync(id, request, agencyId.Value);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating inventory item {ItemId}", id);
            return BadRequest(BaseResponse<InventoryDto>.ErrorResult("Failed to update inventory item"));
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<BaseResponse>> DeleteInventoryItem(Guid id)
    {
        try
        {
            var agencyId = GetAgencyIdFromRequest();
            if (agencyId == null)
            {
                return BadRequest(BaseResponse.ErrorResult("Agency ID not found"));
            }

            var result = await _inventoryService.DeleteInventoryItemAsync(id, agencyId.Value);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting inventory item {ItemId}", id);
            return BadRequest(BaseResponse.ErrorResult("Failed to delete inventory item"));
        }
    }

    [HttpPost("search")]
    public async Task<ActionResult<PagedResponse<InventoryDto>>> SearchInventory([FromBody] SearchInventoryRequest request)
    {
        try
        {
            var agencyId = GetAgencyIdFromRequest();
            if (agencyId == null)
            {
                return BadRequest(PagedResponse<InventoryDto>.ErrorResult("Agency ID not found"));
            }

            request.AgencyId = agencyId.Value;
            var result = await _inventoryService.SearchInventoryAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching inventory");
            return BadRequest(PagedResponse<InventoryDto>.ErrorResult("Failed to search inventory"));
        }
    }

    private Guid? GetAgencyIdFromRequest()
    {
        var agencyIdClaim = User.FindFirst("agency_id")?.Value ?? 
                           Request.Headers["X-Agency-Id"].FirstOrDefault();
        
        return Guid.TryParse(agencyIdClaim, out var agencyId) ? agencyId : null;
    }

    private Guid? GetUserIdFromRequest()
    {
        var userIdClaim = User.FindFirst("user_id")?.Value ?? 
                         Request.Headers["X-User-Id"].FirstOrDefault();
        
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
