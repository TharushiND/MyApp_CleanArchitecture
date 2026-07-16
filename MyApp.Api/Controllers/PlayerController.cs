using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Dto;
using MyApp.Application.Constants;
using MyApp.Application.Interfaces;
using MyApp.Application.Services;
using MyApp.Domain.entities;

namespace MyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerService _playerService;
        private readonly ILogger<PlayerController> _logger;

        public PlayerController(IPlayerService playerService, ILogger<PlayerController> logger)
        {
            _playerService = playerService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAllPlayers()
        {
            try
            {
                _logger.LogInformation("Getting all players");
                var players = _playerService.GetAllPlayers();
                _logger.LogInformation("200 OK - Retrieved all players successfully");

                var response =
                    new CommonResponse<List<PlayerDto>>
                    {
                        Success = true,
                        StatusCode = 200,
                        Message =SuccessMessages.PlayerCreated,
                        Data = players
                    };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
               "Error occurred while retrieving students");
                return StatusCode(
                    500,
                    new CommonResponse<object>
                    {
                        Success = false,
                        StatusCode = 500,
                        Message = ErrorMessages.PlayerNotFound,
                        Data = null
                    });
            }


        }


        [HttpPost]
        public IActionResult AddPlayer([FromBody] CreatePlayerDto dto)
        {
            try
            {
                _logger.LogInformation("Adding player {Name}", dto.Name);
                var player = _playerService.AddPlayer(dto);
                _logger.LogInformation("Student created with ID {Id}", player.Id);

                return StatusCode(201,
                    new CommonResponse<PlayerDto>
                    {
                        Success = true,
                        StatusCode = 201,
                        Message = SuccessMessages.PlayerCreated,
                        Data = player
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occurred while creating players");
                return StatusCode(
                    500,
                    new CommonResponse<object>
                    {
                        Success = false,
                        StatusCode = 500,
                        Message = ErrorMessages.InternalServerError,
                        Data = null
                    });
            }
        }

        [HttpPut("{Id}")]
        public IActionResult UpdatePlayer([FromRoute] int Id, [FromBody] UpdatePlayerDto dto)
        {
            try
            {
                _logger.LogInformation("Getting the player to update");
                var player = _playerService.UpdatePlayer(Id, dto);
                _logger.LogInformation("200 OK - updated the player successfully");

                var response =
                    new CommonResponse<object>
                    {
                        Success = true,
                        StatusCode = 200,
                        Message = SuccessMessages.PlayerUpdated,
                        Data = player
                    };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
               "Error occurred while retrieving player");
                return StatusCode(
                    500,
                    new CommonResponse<object>
                    {
                        Success = false,
                        StatusCode = 500,
                        Message = ErrorMessages.InternalServerError,
                        Data = null
                    });
            }
        }
            [HttpGet("{id}")]
            public IActionResult GetPlayerById(int id)
            {
                try
                {
                    var player = _playerService.GetPlayerById(id);

                    if (player == null)
                    {
                        return NotFound(new CommonResponse<object>
                        {
                            Success = false,
                            StatusCode = 404,
                            Message = ErrorMessages.PlayerNotFound,
                            Data = null
                        });
                    }

                    return Ok(new CommonResponse<PlayerDetailsDto>
                    {
                        Success = true,
                        StatusCode = 200,
                        Message = SuccessMessages.PlayerRetrievedById,
                        Data = player
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error retrieving player");

                    return StatusCode(500,
                        new CommonResponse<object>
                        {
                            Success = false,
                            StatusCode = 500,
                            Message = ErrorMessages.InternalServerError,
                            Data = null
                        });
                }
            }

        [HttpPost("assign")]
        public IActionResult AssignPlayer([FromBody] AssignPlayerDto dto)
        {
            var result = _playerService.AssignPlayer(dto);

            return Ok(new CommonResponse<AssignPlayerDto>
            {
                Success = true,
                StatusCode = 200,
                Message =SuccessMessages.PlayerAssigned,
                Data = result
            });
        }

        [HttpDelete("{id}")]
            public IActionResult DeletePlayer(int id)
            {
                try
                {
                    var player = _playerService.DeletePlayer(id);

                    if (player == null)
                    {
                        return NotFound(new CommonResponse<object>
                        {
                            Success = false,
                            StatusCode = 404,
                            Message =ErrorMessages.PlayerNotFound,
                            Data = null
                        });
                    }

                    return Ok(new CommonResponse<PlayerDto>
                    {
                        Success = true,
                        StatusCode = 200,
                        Message = SuccessMessages.PlayerDeleted,
                        Data = player
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error deleting player");

                    return StatusCode(500,
                        new CommonResponse<object>
                        {
                            Success = false,
                            StatusCode = 500,
                            Message = ErrorMessages.InternalServerError,
                            Data = null
                        });
                }
            }
    }
}
