using GestionnaireDepenses.Models;
using GestionnaireDepenses.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionnaireDepenses.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FactureController : ControllerBase
    {
        private readonly IFactureService _factureService;

        public FactureController(IFactureService factureService)
        {
            _factureService = factureService;
        }

        // GET: api/Facture
        [HttpGet]
        public ActionResult<List<Facture>> ObtenirToutes()
        {
            return Ok(_factureService.ObtenirToutes());
        }

        // GET: api/Facture/5
        [HttpGet("{id}")]
        public ActionResult<Facture> ObtenirParId(int id)
        {
            Facture? facture = _factureService.ObtenirParId(id);

            if (facture == null)
            {
                return NotFound("Facture introuvable.");
            }

            return Ok(facture);
        }

        // POST: api/Facture
        [HttpPost]
        public ActionResult<Facture> Ajouter(Facture facture)
        {
            try
            {
                Facture nouvelleFacture = _factureService.Ajouter(facture);

                return CreatedAtAction(
                    nameof(ObtenirParId),
                    new { id = nouvelleFacture.Id },
                    nouvelleFacture
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Facture/5
        [HttpPut("{id}")]
        public IActionResult Modifier(int id, Facture facture)
        {
            try
            {
                facture.Id = id;

                bool resultat = _factureService.Modifier(facture);

                if (!resultat)
                {
                    return NotFound("Facture introuvable.");
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/Facture/5
        [HttpDelete("{id}")]
        public IActionResult Supprimer(int id)
        {
            try
            {
                bool resultat = _factureService.Supprimer(id);

                if (!resultat)
                {
                    return NotFound("Facture introuvable.");
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Facture/5/payer
        [HttpPut("{id}/payer")]
        public IActionResult MarquerPayee(int id)
        {
            bool resultat = _factureService.MarquerPayee(id);

            if (!resultat)
            {
                return NotFound("Facture introuvable.");
            }

            return Ok("Facture marquée comme payée.");
        }

        // GET: api/Facture/impayees
        [HttpGet("impayees")]
        public ActionResult<List<Facture>> ObtenirFacturesImpayees()
        {
            return Ok(_factureService.ObtenirFacturesImpayees());
        }

        // GET: api/Facture/en-retard
        [HttpGet("en-retard")]
        public ActionResult<List<Facture>> ObtenirFacturesEnRetard()
        {
            return Ok(_factureService.ObtenirFacturesEnRetard());
        }

        // GET: api/Facture/recherche?texte=eau
        [HttpGet("recherche")]
        public ActionResult<List<Facture>> Rechercher(string texte)
        {
            return Ok(_factureService.Rechercher(texte));
        }
    }
}