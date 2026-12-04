using HekkiCloud.Application.Clubs;
using HekkiCloud.Contracts.Clubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HekkiCloud.Api.Clubs
{
    [ApiController]
    [Authorize]
    [Route("v1/club")]
    public class ClubController(IClubQueries clubQueries) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClubResponse>> GetCurrentAsync(CancellationToken cancellationToken)
        {
            var club = await clubQueries.GetCurrentAsync(cancellationToken);
            if (club == null)
            {
                return NotFound();
            }
            return Ok(new ClubResponse(club.Id, club.Name, club.City));
        }
    }
}
