using AutoMapper;
using Agency.Shared.Domain.Entities;
using Agency.AgencyService.DTOs;

namespace Agency.AgencyService.Mappings;

public class AgencyMappingProfile : Profile
{
    public AgencyMappingProfile()
    {
        CreateMap<AgencyEntity, AgencyDto>();
        CreateMap<CreateAgencyRequest, AgencyEntity>();
        CreateMap<UpdateAgencyRequest, AgencyEntity>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}
