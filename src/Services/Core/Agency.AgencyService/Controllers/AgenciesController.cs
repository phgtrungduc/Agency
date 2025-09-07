using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Agency.Shared.Contracts.Common;
using Agency.AgencyService.Services;
using Agency.AgencyService.DTOs;

namespace Agency.AgencyService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AgenciesController : ControllerBase
{
    private readonly IAgencyManagementService _agencyService;
    private readonly ILogger<AgenciesController> _logger;

    public AgenciesController(IAgencyManagementService agencyService, ILogger<AgenciesController> logger)
    {
        _agencyService = agencyService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<AgencyDto>>> GetAgencies([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var result = await _agencyService.GetAgenciesAsync(page, pageSize);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting agencies");
            return BadRequest(PagedResponse<AgencyDto>.ErrorResult("Failed to get agencies"));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BaseResponse<AgencyDto>>> GetAgency(Guid id)
    {
        try
        {
            var result = await _agencyService.GetAgencyAsync(id);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting agency {AgencyId}", id);
            return BadRequest(BaseResponse<AgencyDto>.ErrorResult("Failed to get agency"));
        }
    }

    [HttpPost]
    public async Task<ActionResult<BaseResponse<AgencyDto>>> CreateAgency([FromBody] CreateAgencyRequest request)
    {
        try
        {
            var result = await _agencyService.CreateAgencyAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating agency {AgencyName}", request.Name);
            return BadRequest(BaseResponse<AgencyDto>.ErrorResult("Failed to create agency"));
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BaseResponse<AgencyDto>>> UpdateAgency(Guid id, [FromBody] UpdateAgencyRequest request)
    {
        try
        {
            var result = await _agencyService.UpdateAgencyAsync(id, request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating agency {AgencyId}", id);
            return BadRequest(BaseResponse<AgencyDto>.ErrorResult("Failed to update agency"));
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<BaseResponse>> DeleteAgency(Guid id)
    {
        try
        {
            var result = await _agencyService.DeleteAgencyAsync(id);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting agency {AgencyId}", id);
            return BadRequest(BaseResponse.ErrorResult("Failed to delete agency"));
        }
    }
}
