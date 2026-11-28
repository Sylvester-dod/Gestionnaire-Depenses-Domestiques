using GestionnaireDepenses.Models;
using GestionnaireDepenses.Repositories.Interfaces;

namespace GestionnaireDepenses.Repositories.Implementations
{
    public class BudgetRepositoryImpl : IBudgetRepository
    {
        private readonly List<Budget> _budgets = new();

        private int _prochainId = 1;

        public Budget Ajouter(Budget budget)
        {
            budget.Id = _prochainId++;

            _budgets.Add(budget);

            return budget;
        }

        public List<Budget> ObtenirTous()
        {
            return _budgets.ToList();
        }

        public Budget? ObtenirParId(int id)
        {
            return _budgets.FirstOrDefault(b => b.Id == id);
        }

        public Budget? ObtenirParMoisEtAnnee(int mois, int annee)
        {
            return _budgets.FirstOrDefault(
                b => b.Mois == mois && b.Annee == annee
            );
        }

        public bool Modifier(Budget budget)
        {
            Budget? budgetExistant = ObtenirParId(budget.Id);

            if (budgetExistant == null)
            {
                return false;
            }

            budgetExistant.Montant = budget.Montant;
            budgetExistant.Mois = budget.Mois;
            budgetExistant.Annee = budget.Annee;

            return true;
        }

        public bool Supprimer(int id)
        {
            Budget? budget = ObtenirParId(id);

            if (budget == null)
            {
                return false;
            }

            _budgets.Remove(budget);

            return true;
        }
    }
}