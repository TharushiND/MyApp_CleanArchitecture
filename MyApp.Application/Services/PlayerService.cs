using AutoMapper;
using MyApp.Application.Dto;
using MyApp.Application.Interfaces;
using MyApp.Domain.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Services
{
    public class PlayerService :IPlayerService
    {
        private readonly IPlayerRepository _playerRepository;
        private readonly IMapper _mapper;

        public PlayerService(IPlayerRepository playerRepository, IMapper mapper)
        {
            _playerRepository = playerRepository;
            _mapper = mapper;
        }
        public List<PlayerDto> GetAllPlayers()
        {
            var players = _playerRepository.GetAll();

            return _mapper.Map<List<PlayerDto>>(players);
        }

        public PlayerDto AddPlayer(CreatePlayerDto dto)
        {
            var player = _mapper.Map<Player>(dto);
            _playerRepository.Add(player);
            _playerRepository.SaveChanges();
            return _mapper.Map<PlayerDto>(player);

      
        }

        public PlayerDetailsDto? GetPlayerById(int id)
        {
            var player = _playerRepository.GetPlayerById(id);

            if (player == null)
                return null;

            return _mapper.Map<PlayerDetailsDto>(player);
        }


        public PlayerDto? UpdatePlayer(int Id, UpdatePlayerDto dto)
        {
            var player = _playerRepository.GetPlayerById(Id);

            if (player == null)
                return null;

            _mapper.Map(dto, player);

            _playerRepository.Update(player);
            _playerRepository.SaveChanges();

            return _mapper.Map<PlayerDto>(player);
        }

        public AssignPlayerDto AssignPlayer(AssignPlayerDto dto)
        {
            var playerMatch = _mapper.Map<PlayerMatchMapping>(dto);

            _playerRepository.AssignPlayer(playerMatch);
            _playerRepository.SaveChanges();

            return _mapper.Map<AssignPlayerDto>(playerMatch);
        }

        public PlayerDto? DeletePlayer(int id)
        {
            var player = _playerRepository.GetPlayerById(id);

            if (player == null)
                return null;

            _playerRepository.Delete(player);
            _playerRepository.SaveChanges();

            return _mapper.Map<PlayerDto>(player);
        }
}
}
