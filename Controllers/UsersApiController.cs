using Microsoft.AspNetCore.Mvc;
using MvcMovie.Models;
using MvcMovie.Services;

namespace MvcMovie.Controllers;

[ApiController]
[Route("api/users")]
public class UsersApiController : ControllerBase
{
    private readonly RecommendationService _recommendationService;

    public UsersApiController(RecommendationService recommendationService)
    {
        _recommendationService = recommendationService;
    }

    // GET: /api/users/{id}/recommendations
    [HttpGet("{id:int}/recommendations")]
    public ActionResult<UserRecommendationViewModel> GetRecommendations(int id)
    {
        var result = _recommendationService.GetRecommendationsForUser(id);
        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}