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
            CreateMap<AdminCreateUserRequest, User>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.UserName ?? string.Empty))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? string.Empty))
                .ForMember(dest => dest.HashedPassword, opt => opt.Ignore())
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.Level, opt => opt.Ignore())
                .ForMember(dest => dest.Currency, opt => opt.Ignore());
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
