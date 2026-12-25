using EnseignementService.Services;
using Microsoft.AspNetCore.Mvc;

namespace EnseignementService.Controllers
{
    [ApiController]
    [Route("api/enseignement")]
    public class EnseignementController : ControllerBase
    {
        private readonly CoursRemote _coursRemote;

        public EnseignementController(CoursRemote coursRemote)
        {
            _coursRemote = coursRemote;
        }

        // GET: api/enseignement/cours/5
        [HttpGet("cours/{id}")]
        public async Task<IActionResult> GetCours(int id, CancellationToken cancellationToken)
        {
            using var response = await _coursRemote.GetCoursAsync(id, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            return StatusCode(
                (int)response.StatusCode,
                new { status = (int)response.StatusCode, content });
        }
    }
}
