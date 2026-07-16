using MyApp.Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Interfaces
{
    public interface IMatchService
    {
        List<MatchDto> GetAllMatches();

        MatchDto AddMatch(CreateMatchDto dto);

        MatchDetailsDto? GetMatchById(int id);

        MatchDto? UpdateMatch(int id, UpdateMatchDto dto);

        MatchDto? DeleteMatch(int id);
    }
}
