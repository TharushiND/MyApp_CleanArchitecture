using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Constants;
using MyApp.Application.Dto;
using MyApp.Application.Interfaces;
using MyApp.Domain.entities;

namespace MyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchController : ControllerBase
    {
        private readonly IMatchService _matchService;
        private readonly ILogger<MatchController> _logger;

        public MatchController(
            IMatchService matchService,
            ILogger<MatchController> logger)
        {
            _matchService = matchService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAllMatches()
        {
            try
            {
                _logger.LogInformation("Getting all matches");

                var matches = _matchService.GetAllMatches();

                return Ok(new CommonResponse<List<MatchDto>>
                {
                    Success = true,
                    StatusCode = 200,
                    Message = SuccessMessages.MatchesRetrieved,
                    Data = matches
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving matches");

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

        [HttpGet("{id}")]
        public IActionResult GetMatchById([FromRoute]int id)
        {
            try
            {
                var match = _matchService.GetMatchById(id);

                if (match == null)
                {
                    return NotFound(new CommonResponse<object>
                    {
                        Success = false,
                        StatusCode = 404,
                        Message = ErrorMessages.MatchNotFound,
                        Data = null
                    });
                }

                return Ok(new CommonResponse<MatchDetailsDto>
                {
                    Success = true,
                    StatusCode = 200,
                    Message = SuccessMessages.MatchRetrievedById,
                    Data = match
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving match");

                return StatusCode(500,
                    new CommonResponse<object>
                    {
                        Success = false,
                        StatusCode = 500,
                        Message =ErrorMessages.InternalServerError,
                        Data = null
                    });
            }
        }

        [HttpPost]
        public IActionResult AddMatch([FromBody] CreateMatchDto dto)
        {
            try
            {
                var match = _matchService.AddMatch(dto);

                return StatusCode(201,
                    new CommonResponse<MatchDto>
                    {
                        Success = true,
                        StatusCode = 201,
                        Message = SuccessMessages.MatchCreated,
                        Data = match
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating match");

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

        [HttpPut("{id}")]
        public IActionResult UpdateMatch([FromRoute]int id, [FromBody] UpdateMatchDto dto)
        {
            try
            {
                var match = _matchService.UpdateMatch(id, dto);

                if (match == null)
                {
                    return NotFound(new CommonResponse<object>
                    {
                        Success = false,
                        StatusCode = 404,
                        Message = ErrorMessages.MatchNotFound,
                        Data = null
                    });
                }

                return Ok(new CommonResponse<MatchDto>
                {
                    Success = true,
                    StatusCode = 200,
                    Message = SuccessMessages.MatchUpdated,
                    Data = match
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating match");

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

        [HttpDelete("{id}")]
        public IActionResult DeleteMatch([FromRoute] int id)
        {
            try
            {
                var match = _matchService.DeleteMatch(id);

                if (match == null)
                {
                    return NotFound(new CommonResponse<object>
                    {
                        Success = false,
                        StatusCode = 404,
                        Message = ErrorMessages.MatchNotFound,
                        Data = null
                    });
                }

                return Ok(new CommonResponse<MatchDto>
                {
                    Success = true,
                    StatusCode = 200,
                    Message = SuccessMessages.MatchDeleted,
                    Data = match
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting match");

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