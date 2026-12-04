using Microsoft.AspNetCore.Mvc;
using ModuleService.Services;

namespace ModuleService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppController : ControllerBase
    {
        private readonly IService _service;

        public AppController(IService service)
        {
            _service = service;
        }

        // GET: api/app/niveaux
        [HttpGet("niveaux")]
        public IActionResult GetAllNiveaux()
        {
            var niveaux = _service.GetAllNiveaux();
            return Ok(niveaux);
        }

        // GET: api/app/niveau/5
        [HttpGet("niveau/{id}")]
        public IActionResult GetNiveauById(long id)
        {
            var niveau = _service.GetNiveauById(id);

            // Si le niveau n'existe pas, on renvoie une erreur 404
            if (niveau == null)
            {
                return NotFound($"Le niveau avec l'ID {id} n'existe pas.");
            }

            // Sinon on renvoie le niveau avec un code 200
            return Ok(niveau);
        }

        // POST: api/app/generate-content
        [HttpPost("generate-content")]
        public async Task<IActionResult> GenerateContent([FromBody] GenerateContentRequest request)
        {
            // Vérifier que le prompt n'est pas vide
            if (request == null || string.IsNullOrWhiteSpace(request.Prompt))
            {
                return BadRequest("Le prompt ne peut pas être vide.");
            }

            var content = await _service.GetChapiterContenu(request.Prompt);
            return Ok(new { content });
        }
    }

    public class GenerateContentRequest
    {
        public string? Prompt { get; set; }
    }
}