using AutoMapper;
using MyApp.Application.Dto;
using MyApp.Domain.entities;

namespace MyApp.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Player, PlayerDto>();

        CreateMap<CreatePlayerDto, Player>();

        CreateMap<UpdatePlayerDto, Player>();

        CreateMap<Player, PlayerDetailsDto>()
            .ForMember(dest => dest.Matches,
        opt => opt.MapFrom(src => src.PlayerMaches));



        CreateMap<Match, MatchDto>();

        CreateMap<Match, MatchDetailsDto>();

        CreateMap<CreateMatchDto, Match>();

        CreateMap<UpdateMatchDto, Match>();

        CreateMap<Match, MatchDetailsDto>()
            .ForMember(dest => dest.Players,
        opt => opt.MapFrom(src => src.PlayerMatches));

        CreateMap<PlayerMatchMapping, MatchPlayerDto>()
            .ForMember(dest => dest.PlayerId,
        opt => opt.MapFrom(src => src.Player.Id))
            .ForMember(dest => dest.PlayerName,
        opt => opt.MapFrom(src => src.Player.Name));

        CreateMap<PlayerMatchMapping, PlayerMatchDto>()
            .ForMember(dest => dest.MatchId,
        opt => opt.MapFrom(src => src.Match.Id))
            .ForMember(dest => dest.MatchName,
        opt => opt.MapFrom(src => src.Match.Name));

        CreateMap<AssignPlayerDto, PlayerMatchMapping>();

        CreateMap<PlayerMatchMapping, AssignPlayerDto>();
    }
}