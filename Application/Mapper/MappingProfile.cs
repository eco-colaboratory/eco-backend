using Application.DTOs.ApiConfig;
using Application.DTOs.Decor;
using Application.DTOs.FlowerTemplate;
using Application.DTOs.FocusSession;
using Application.DTOs.GameTip;
using Application.DTOs.Garden;
using Application.DTOs.GiftCode;
using Application.DTOs.Inventory;
using Application.DTOs.Item;
using Application.DTOs.Synergy;
using Application.DTOs.User;
using AutoMapper;
using Domain.Entities;

namespace Application.Mapper
{
    public class MappingProfile : Profile
    {
        private static List<int> ParseOwnedCharacters(string? json)
        {
            if (string.IsNullOrEmpty(json)) return new List<int> { 0 };
            return System.Text.Json.JsonSerializer.Deserialize<List<int>>(json,
                (System.Text.Json.JsonSerializerOptions?)null) ?? new List<int> { 0 };
        }

        public MappingProfile()
        {
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.CurrentXp, opt => opt.MapFrom(src => src.CurrentXP))
                .ForMember(dest => dest.VitalityReadyAt, opt => opt.MapFrom(src => src.VitalityReadyAt))
                .ForMember(dest => dest.OwnedCharacters, opt => opt.MapFrom(src => ParseOwnedCharacters(src.OwnedCharacterIndices)))
                .ReverseMap()
                .ForMember(dest => dest.OwnedCharacterIndices, opt => opt.Ignore());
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

            CreateMap<GameTip, GameTipDto>().ReverseMap();
            CreateMap<AddGameTipRequest, GameTip>();

            CreateMap<ApiConfig, ApiConfigDto>();
            CreateMap<AddApiConfigRequest, ApiConfig>();

            // Garden mappings
            CreateMap<UserGarden, GardenStateDto>()
                .ForMember(dest => dest.GardenId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Plots, opt => opt.MapFrom(src => src.Plots));

            CreateMap<Plot, PlotDto>()
                .ForMember(dest => dest.PlotId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.PlantedFlower, opt => opt.MapFrom(src =>
                    src.PlantedFlower != null && !src.PlantedFlower.IsDeleted ? src.PlantedFlower : null));

            CreateMap<PlantedFlower, PlantedFlowerDto>();

            // FocusSession mappings
            CreateMap<FocusSession, FocusSessionDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.RewardItems, opt => opt.Ignore());

            // Inventory mappings
            CreateMap<UserInventory, InventoryDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.InventoryItems));

            CreateMap<InventoryItem, InventoryItemDto>()
                .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Item != null ? src.Item.Name : null))
                .ForMember(dest => dest.FlowerTemplateName, opt => opt.MapFrom(src => src.FlowerTemplate != null ? src.FlowerTemplate.Name : null))
                .ForMember(dest => dest.DecorName, opt => opt.MapFrom(src => src.Decor != null ? src.Decor.Name : null))
                .ForMember(dest => dest.DecorSlug, opt => opt.MapFrom(src => src.Decor != null ? src.Decor.ImageUrl : null));

            // GiftCode mappings
            CreateMap<GiftCode, GiftCodeDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()));
            CreateMap<GiftCodeReward, GiftCodeRewardDto>();
        }
    }
}

