using AutoMapper;
using Agency.Shared.Domain.Entities;
using Agency.InventoryService.DTOs;

namespace Agency.InventoryService.Mappings;

public class InventoryMappingProfile : Profile
{
    public InventoryMappingProfile()
    {
        CreateMap<InventoryEntity, InventoryDto>();
        CreateMap<CreateInventoryRequest, InventoryEntity>();
        CreateMap<UpdateInventoryRequest, InventoryEntity>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}
