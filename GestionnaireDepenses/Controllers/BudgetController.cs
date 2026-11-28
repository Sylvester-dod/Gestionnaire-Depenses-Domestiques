using GestionnaireDepenses.Models;
using GestionnaireDepenses.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionnaireDepenses.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BudgetController : ControllerBase
    {
        private readonly IBudgetService _budgetService;

        public BudgetController(IBudgetService budgetService)
        {
            _budgetService = budgetService;
        }

        // POST: api/Budget
        [HttpPost]
        public ActionResult<Budget> ConfigurerBudget(Budget budget)
        {
            try
            {
                Budget budgetConfigure =
                    _budgetService.ConfigurerBudget(budget);

                return Ok(budgetConfigure);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/Budget?mois=11&annee=2026
        [HttpGet]
        public ActionResult<Budget> ObtenirBudget(int mois, int annee)
        {
            try
            {
                Budget? budget = _budgetService.ObtenirBudget(mois, annee);

                if (budget == null)
                {
                    return NotFound("Aucun budget trouvé pour cette période.");
                }

                return Ok(budget);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/Budget/total-depenses?mois=11&annee=2026
        [HttpGet("total-depenses")]
        public ActionResult<decimal> CalculerTotalDepenses(
            int mois,
            int annee)
        {
            try
            {
                return Ok(
                    _budgetService.CalculerTotalDepenses(mois, annee)
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/Budget/solde?mois=11&annee=2026
        [HttpGet("solde")]
        public ActionResult<decimal> CalculerSolde(
            int mois,
            int annee)
        {
            try
            {
                return Ok(
                    _budgetService.CalculerSolde(mois, annee)
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/Budget/pourcentage?mois=11&annee=2026
        [HttpGet("pourcentage")]
        public ActionResult<decimal> CalculerPourcentageUtilise(
            int mois,
            int annee)
        {
            try
            {
                return Ok(
                    _budgetService.CalculerPourcentageUtilise(mois, annee)
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/Budget/alerte?mois=11&annee=2026
        [HttpGet("alerte")]
        public ActionResult<string> ObtenirAlerteBudget(
            int mois,
            int annee)
        {
            try
            {
                return Ok(
                    _budgetService.ObtenirAlerteBudget(mois, annee)
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}