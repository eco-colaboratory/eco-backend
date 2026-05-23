using Application.DTOs.ApiConfig;
using Application.DTOs.Decor;
using Application.DTOs.FlowerTemplate;
using Application.DTOs.Item;
using Application.DTOs.Synergy;
using Application.DTOs.User;
using AutoMapper;
using Domain.Entities;

namespace Application.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<FlowerTemplate, FlowerTemplateDto>().ReverseMap();
            CreateMap<AddFlowerTemplateRequest, FlowerTemplate>().ReverseMap();

            CreateMap<Synergy, SynergyDto>().ReverseMap();
            CreateMap<AddSynergyRequest, Synergy>().ReverseMap();

            CreateMap<Decor, DecorDto>().ReverseMap();
            CreateMap<AddDecorRequest, Decor>().ReverseMap();

            CreateMap<Item, ItemDto>().ReverseMap();
            CreateMap<AddItemRequest, Item>().ReverseMap();

            CreateMap<ApiConfig, ApiConfigDto>();
            CreateMap<AddApiConfigRequest, ApiConfig>();
        }
    }
}
