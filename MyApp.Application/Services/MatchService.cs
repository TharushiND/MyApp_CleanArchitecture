using AutoMapper;
using MyApp.Application.Dto;
using MyApp.Application.Interfaces;
using MyApp.Domain.entities;

namespace MyApp.Application.Services
{
    public class MatchService : IMatchService
    {
        private readonly IMatchRepository _matchRepository;
        private readonly IMapper _mapper;

        public MatchService(
            IMatchRepository matchRepository,
            IMapper mapper)
        {
            _matchRepository = matchRepository;
            _mapper = mapper;
        }

        public List<MatchDto> GetAllMatches()
        {
            var matches = _matchRepository.GetAll();

            return _mapper.Map<List<MatchDto>>(matches);
        }

        public MatchDto AddMatch(CreateMatchDto dto)
        {
            var match = _mapper.Map<Match>(dto);

            _matchRepository.Add(match);
            _matchRepository.SaveChanges();

            return _mapper.Map<MatchDto>(match);
        }

        public MatchDetailsDto? GetMatchById(int id)
        {
            var match = _matchRepository.GetMatchById(id);

            if (match == null)
                return null;

            return _mapper.Map<MatchDetailsDto>(match);
        }

        public MatchDto? UpdateMatch(int id, UpdateMatchDto dto)
        {
            var match = _matchRepository.GetMatchById(id);

            if (match == null)
                return null;

            _mapper.Map(dto, match);

            _matchRepository.Update(match);
            _matchRepository.SaveChanges();

            return _mapper.Map<MatchDto>(match);
        }

        public MatchDto? DeleteMatch(int id)
        {
            var match = _matchRepository.GetMatchById(id);

            if (match == null)
                return null;

            _matchRepository.Delete(match);
            _matchRepository.SaveChanges();

            return _mapper.Map<MatchDto>(match);
        }
    }
}