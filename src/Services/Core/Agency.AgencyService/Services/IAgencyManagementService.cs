using Agency.Shared.Contracts.Common;
using Agency.AgencyService.DTOs;

namespace Agency.AgencyService.Services;

public interface IAgencyManagementService
{
    Task<PagedResponse<AgencyDto>> GetAgenciesAsync(int page, int pageSize);
    Task<BaseResponse<AgencyDto>> GetAgencyAsync(Guid agencyId);
    Task<BaseResponse<AgencyDto>> CreateAgencyAsync(CreateAgencyRequest request);
    Task<BaseResponse<AgencyDto>> UpdateAgencyAsync(Guid agencyId, UpdateAgencyRequest request);
    Task<BaseResponse> DeleteAgencyAsync(Guid agencyId);
}
