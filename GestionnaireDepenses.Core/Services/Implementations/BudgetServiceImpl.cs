using GestionnaireDepenses.Models;
using GestionnaireDepenses.Repositories.Interfaces;
using GestionnaireDepenses.Services.Interfaces;

namespace GestionnaireDepenses.Services.Implementations
{
    public class BudgetServiceImpl : IBudgetService
    {
        private readonly IBudgetRepository _budgetRepository;
        private readonly IDepenseRepository _depenseRepository;

        public BudgetServiceImpl(
            IBudgetRepository budgetRepository,
            IDepenseRepository depenseRepository)
        {
            _budgetRepository = budgetRepository;
            _depenseRepository = depenseRepository;
        }

        public Budget ConfigurerBudget(Budget budget)
        {
            if (budget == null)
            {
                throw new ArgumentNullException(nameof(budget));
            }

            if (budget.Montant <= 0)
            {
                throw new ArgumentException(
                    "Le montant du budget doit être supérieur à zéro."
                );
            }

            if (budget.Mois < 1 || budget.Mois > 12)
            {
                throw new ArgumentException(
                    "Le mois doit être compris entre 1 et 12."
                );
            }

            if (budget.Annee < 2000)
            {
                throw new ArgumentException("Année invalide.");
            }

            Budget? budgetExistant =
                _budgetRepository.ObtenirParMoisEtAnnee(
                    budget.Mois,
                    budget.Annee
                );

            if (budgetExistant != null)
            {
                budgetExistant.Montant = budget.Montant;

                _budgetRepository.Modifier(budgetExistant);

                return budgetExistant;
            }

            return _budgetRepository.Ajouter(budget);
        }

        public Budget? ObtenirBudget(int mois, int annee)
        {
            ValiderMoisAnnee(mois, annee);

            return _budgetRepository.ObtenirParMoisEtAnnee(
                mois,
                annee
            );
        }

        public decimal CalculerTotalDepenses(int mois, int annee)
{
    ValiderMoisAnnee(mois, annee);

    DateTime debutMois = new DateTime(annee, mois, 1);
    DateTime debutMoisSuivant = debutMois.AddMonths(1);

    return _depenseRepository.ObtenirToutes()
        .Where(d => d.Date >= debutMois &&
                    d.Date < debutMoisSuivant)
        .Sum(d => d.Montant);
}

        public decimal CalculerSolde(int mois, int annee)
        {
            Budget? budget = ObtenirBudget(mois, annee);

            if (budget == null)
            {
                return 0;
            }

            decimal totalDepenses =
                CalculerTotalDepenses(mois, annee);

            return budget.Montant - totalDepenses;
        }

        public decimal CalculerPourcentageUtilise(int mois, int annee)
        {
            Budget? budget = ObtenirBudget(mois, annee);

            if (budget == null || budget.Montant <= 0)
            {
                return 0;
            }

            decimal totalDepenses =
                CalculerTotalDepenses(mois, annee);

            return totalDepenses / budget.Montant * 100;
        }

        public string ObtenirAlerteBudget(int mois, int annee)
        {
            Budget? budget = ObtenirBudget(mois, annee);

            if (budget == null)
            {
                return "Aucun budget n'est défini pour ce mois.";
            }

            decimal pourcentage =
                CalculerPourcentageUtilise(mois, annee);

            if (pourcentage >= 100)
            {
                return "Attention : le budget est dépassé.";
            }

            if (pourcentage >= 80)
            {
                return "Attention : vous avez utilisé au moins 80 % du budget.";
            }

            return "Budget sous contrôle.";
        }

        private void ValiderMoisAnnee(int mois, int annee)
        {
            if (mois < 1 || mois > 12)
            {
                throw new ArgumentException("Mois invalide.");
            }

            if (annee < 2000)
            {
                throw new ArgumentException("Année invalide.");
            }
        }
    }
}