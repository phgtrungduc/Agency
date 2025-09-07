using Agency.Shared.Contracts.Common;
using Agency.InventoryService.DTOs;

namespace Agency.InventoryService.Services;

public interface IInventoryManagementService
{
    Task<PagedResponse<InventoryDto>> GetInventoryAsync(Guid agencyId, int page, int pageSize, string? domain = null, string? status = null, string? search = null);
    Task<BaseResponse<InventoryDto>> GetInventoryItemAsync(Guid itemId, Guid agencyId);
    Task<BaseResponse<InventoryDto>> CreateInventoryItemAsync(CreateInventoryRequest request);
    Task<BaseResponse<InventoryDto>> UpdateInventoryItemAsync(Guid itemId, UpdateInventoryRequest request, Guid agencyId);
    Task<BaseResponse> DeleteInventoryItemAsync(Guid itemId, Guid agencyId);
    Task<PagedResponse<InventoryDto>> SearchInventoryAsync(SearchInventoryRequest request);
}
