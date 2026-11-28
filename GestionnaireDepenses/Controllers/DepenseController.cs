using GestionnaireDepenses.Models;
using GestionnaireDepenses.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionnaireDepenses.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepenseController : ControllerBase
    {
        private readonly IDepenseService _depenseService;

        public DepenseController(IDepenseService depenseService)
        {
            _depenseService = depenseService;
        }

        // GET: api/Depense
        [HttpGet]
        public ActionResult<List<Depense>> ObtenirToutes()
        {
            return Ok(_depenseService.ObtenirToutes());
        }

        // GET: api/Depense/5
        [HttpGet("{id}")]
        public ActionResult<Depense> ObtenirParId(int id)
        {
            Depense? depense = _depenseService.ObtenirParId(id);

            if (depense == null)
            {
                return NotFound("Dépense introuvable.");
            }

            return Ok(depense);
        }

        // POST: api/Depense
        [HttpPost]
        public ActionResult<Depense> Ajouter(Depense depense)
        {
            try
            {
                Depense nouvelleDepense = _depenseService.Ajouter(depense);

                return CreatedAtAction(
                    nameof(ObtenirParId),
                    new { id = nouvelleDepense.Id },
                    nouvelleDepense
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Depense/5
        [HttpPut("{id}")]
        public IActionResult Modifier(int id, Depense depense)
        {
            try
            {
                depense.Id = id;

                bool resultat = _depenseService.Modifier(depense);

                if (!resultat)
                {
                    return NotFound("Dépense introuvable.");
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/Depense/5
        [HttpDelete("{id}")]
        public IActionResult Supprimer(int id)
        {
            try
            {
                bool resultat = _depenseService.Supprimer(id);

                if (!resultat)
                {
                    return NotFound("Dépense introuvable.");
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/Depense/recherche?texte=electricite
        [HttpGet("recherche")]
        public ActionResult<List<Depense>> Rechercher(string texte)
        {
            return Ok(_depenseService.Rechercher(texte));
        }

        // GET: api/Depense/categorie/Alimentation
        [HttpGet("categorie/{categorie}")]
        public ActionResult<List<Depense>> ObtenirParCategorie(string categorie)
        {
            return Ok(_depenseService.ObtenirParCategorie(categorie));
        }

        // GET: api/Depense/periode?debut=2026-11-01&fin=2026-11-30
        [HttpGet("periode")]
        public ActionResult<List<Depense>> ObtenirParPeriode(
            DateTime debut,
            DateTime fin)
        {
            try
            {
                return Ok(_depenseService.ObtenirParPeriode(debut, fin));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}