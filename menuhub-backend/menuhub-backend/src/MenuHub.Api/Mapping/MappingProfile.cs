using AutoMapper;
using MenuHub.Api.Contracts;
using MenuHub.Api.Domain;

namespace MenuHub.Api.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<MenuItem, MenuItemDto>();
        CreateMap<MenuCategory, MenuCategoryDto>()
            .ForMember(d => d.Items, o => o.MapFrom(s => s.Items));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.Name, o => o.MapFrom(s => s.MenuItem!.Name));
        CreateMap<Order, OrderDto>();
    }
}
