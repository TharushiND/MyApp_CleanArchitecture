using MyApp.Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Interfaces
{
    public interface IPlayerService
    {
        List<PlayerDto> GetAllPlayers();
        PlayerDto AddPlayer(CreatePlayerDto dto);

        PlayerDto? UpdatePlayer(int id,UpdatePlayerDto dto);

        PlayerDetailsDto? GetPlayerById(int id);

        AssignPlayerDto AssignPlayer(AssignPlayerDto dto);

        PlayerDto? DeletePlayer(int id);
    }
}
