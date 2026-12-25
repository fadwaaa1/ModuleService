using Microsoft.AspNetCore.Mvc;
using ModuleService.Entities;
using ModuleService.Models;
using ModuleService.Services;

namespace ModuleService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppController : ControllerBase
    {
        private readonly IService _service;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AppController> _logger;

        public AppController(
            IService service,
            IWebHostEnvironment environment,
            IConfiguration configuration,
            ILogger<AppController> logger)
        {
            _service = service;
            _environment = environment;
            _configuration = configuration;
            _logger = logger;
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

            if (niveau == null)
            {
                return NotFound($"Le niveau avec l'ID {id} n'existe pas.");
            }

            return Ok(niveau);
        }

        // POST: api/app/generate-content
        [HttpPost("generate-content")]
        public async Task<IActionResult> GenerateContent([FromBody] PromptRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Prompt))
            {
                return BadRequest("Le prompt ne peut pas être vide.");
            }

            var content = await _service.GetChapiterContenu(request.Prompt);
            return Ok(new { content });
        }

        // GET: api/app/cours
        [HttpGet("cours")]
        public IActionResult GetAllCours()
        {
            return Ok(_service.GetAllCours());
        }

        // GET: api/app/cours/5
        [HttpGet("cours/{id}")]
        public async Task<IActionResult> GetCoursById(long id)
        {
            // Simulation de panne (Development uniquement, désactivée par défaut).
            var simulationMode = _configuration["Simulation:Mode"];
            if (_environment.IsDevelopment() && !string.IsNullOrEmpty(simulationMode))
            {
                switch (simulationMode)
                {
                    case "Random":
                        var draw = Random.Shared.Next(1, 11);
                        _logger.LogInformation("Simulation:Mode=Random, tirage = {Draw}", draw);
                        if (draw % 2 == 0)
                        {
                            return StatusCode(500, "Erreur simulée (Simulation:Mode=Random).");
                        }
                        break;
                    case "Error":
                        return StatusCode(500, "Erreur simulée (Simulation:Mode=Error).");
                    case "Delay":
                        await Task.Delay(TimeSpan.FromSeconds(5));
                        break;
                }
            }

            var cours = _service.GetCoursById(id);
            if (cours == null)
            {
                return NotFound($"Le cours avec l'ID {id} n'existe pas.");
            }
            return Ok(cours);
        }

        // POST: api/app/cours/1  (1 = id du niveau parent)
        [HttpPost("cours/{niveauId}")]
        public IActionResult AddCours([FromBody] Cours cours, long niveauId)
        {
            if (_service.GetNiveauById(niveauId) == null)
            {
                return NotFound($"Le niveau avec l'ID {niveauId} n'existe pas.");
            }

            _service.AddCours(cours, niveauId);
            return CreatedAtAction(nameof(GetCoursById), new { id = cours.Id }, cours);
        }

        // PUT: api/app/cours/5
        [HttpPut("cours/{id}")]
        public IActionResult UpdateCours(long id, [FromBody] Cours cours)
        {
            if (_service.GetCoursById(id) == null)
            {
                return NotFound($"Le cours avec l'ID {id} n'existe pas.");
            }

            cours.Id = id;
            _service.UpdateCours(cours);
            return NoContent();
        }

        // DELETE: api/app/cours/5
        [HttpDelete("cours/{id}")]
        public IActionResult DeleteCours(long id)
        {
            if (_service.GetCoursById(id) == null)
            {
                return NotFound($"Le cours avec l'ID {id} n'existe pas.");
            }

            _service.DeleteCours(id);
            return NoContent();
        }

        // GET: api/app/cours/1/chapitres
        [HttpGet("cours/{coursId}/chapitres")]
        public IActionResult GetAllChapitres(long coursId)
        {
            return Ok(_service.GetAllChapitres(coursId));
        }

        // GET: api/app/chapitres/5
        [HttpGet("chapitres/{id}")]
        public IActionResult GetChapitreById(long id)
        {
            var chapitre = _service.GetChapitreById(id);
            if (chapitre == null)
            {
                return NotFound($"Le chapitre avec l'ID {id} n'existe pas.");
            }
            return Ok(chapitre);
        }

        // POST: api/app/cours/1/chapitres
        [HttpPost("cours/{coursId}/chapitres")]
        public IActionResult AddChapitre([FromBody] Chapitre chapitre, long coursId)
        {
            if (_service.GetCoursById(coursId) == null)
            {
                return NotFound($"Le cours avec l'ID {coursId} n'existe pas.");
            }

            _service.AddChapitre(chapitre, coursId);
            return CreatedAtAction(nameof(GetChapitreById), new { id = chapitre.Id }, chapitre);
        }

        // PUT: api/app/chapitres/5
        [HttpPut("chapitres/{id}")]
        public IActionResult UpdateChapitre(long id, [FromBody] Chapitre chapitre)
        {
            if (_service.GetChapitreById(id) == null)
            {
                return NotFound($"Le chapitre avec l'ID {id} n'existe pas.");
            }

            chapitre.Id = id;
            _service.UpdateChapitre(chapitre);
            return NoContent();
        }

        // DELETE: api/app/chapitres/5
        [HttpDelete("chapitres/{id}")]
        public IActionResult DeleteChapitre(long id)
        {
            if (_service.GetChapitreById(id) == null)
            {
                return NotFound($"Le chapitre avec l'ID {id} n'existe pas.");
            }

            _service.DeleteChapitre(id);
            return NoContent();
        }

        // GET: api/app/chapitres/5/activites
        [HttpGet("chapitres/{chapitreId}/activites")]
        public IActionResult GetAllActivites(long chapitreId)
        {
            return Ok(_service.GetAllActivites(chapitreId));
        }

        // GET: api/app/activites/5
        [HttpGet("activites/{id}")]
        public IActionResult GetActiviteById(long id)
        {
            var activite = _service.GetActiviteById(id);
            if (activite == null)
            {
                return NotFound($"L'activité avec l'ID {id} n'existe pas.");
            }
            return Ok(activite);
        }

        // POST: api/app/chapitres/5/activites
        [HttpPost("chapitres/{chapitreId}/activites")]
        public IActionResult AddActivite([FromBody] Activites activite, long chapitreId)
        {
            if (_service.GetChapitreById(chapitreId) == null)
            {
                return NotFound($"Le chapitre avec l'ID {chapitreId} n'existe pas.");
            }

            _service.AddActivite(activite, chapitreId);
            return CreatedAtAction(nameof(GetActiviteById), new { id = activite.Id }, activite);
        }

        // PUT: api/app/activites/5
        [HttpPut("activites/{id}")]
        public IActionResult UpdateActivite(long id, [FromBody] Activites activite)
        {
            if (_service.GetActiviteById(id) == null)
            {
                return NotFound($"L'activité avec l'ID {id} n'existe pas.");
            }

            activite.Id = id;
            _service.UpdateActivite(activite);
            return NoContent();
        }

        // DELETE: api/app/activites/5
        [HttpDelete("activites/{id}")]
        public IActionResult DeleteActivite(long id)
        {
            if (_service.GetActiviteById(id) == null)
            {
                return NotFound($"L'activité avec l'ID {id} n'existe pas.");
            }

            _service.DeleteActivite(id);
            return NoContent();
        }

        // GET: api/app/chapitres/5/prerequis
        [HttpGet("chapitres/{chapitreId}/prerequis")]
        public IActionResult GetAllPrerequis(long chapitreId)
        {
            return Ok(_service.GetAllPrerequis(chapitreId));
        }

        // GET: api/app/prerequis/5
        [HttpGet("prerequis/{id}")]
        public IActionResult GetPrerequisById(long id)
        {
            var prerequis = _service.GetPrerequisById(id);
            if (prerequis == null)
            {
                return NotFound($"Le prérequis avec l'ID {id} n'existe pas.");
            }
            return Ok(prerequis);
        }

        // POST: api/app/chapitres/5/prerequis
        [HttpPost("chapitres/{chapitreId}/prerequis")]
        public IActionResult AddPrerequis([FromBody] Prerequis prerequis, long chapitreId)
        {
            if (_service.GetChapitreById(chapitreId) == null)
            {
                return NotFound($"Le chapitre avec l'ID {chapitreId} n'existe pas.");
            }

            _service.AddPrerequis(prerequis, chapitreId);
            return CreatedAtAction(nameof(GetPrerequisById), new { id = prerequis.Id }, prerequis);
        }

        // PUT: api/app/prerequis/5
        [HttpPut("prerequis/{id}")]
        public IActionResult UpdatePrerequis(long id, [FromBody] Prerequis prerequis)
        {
            if (_service.GetPrerequisById(id) == null)
            {
                return NotFound($"Le prérequis avec l'ID {id} n'existe pas.");
            }

            prerequis.Id = id;
            _service.UpdatePrerequis(prerequis);
            return NoContent();
        }

        // DELETE: api/app/prerequis/5
        [HttpDelete("prerequis/{id}")]
        public IActionResult DeletePrerequis(long id)
        {
            if (_service.GetPrerequisById(id) == null)
            {
                return NotFound($"Le prérequis avec l'ID {id} n'existe pas.");
            }

            _service.DeletePrerequis(id);
            return NoContent();
        }
    }
}
