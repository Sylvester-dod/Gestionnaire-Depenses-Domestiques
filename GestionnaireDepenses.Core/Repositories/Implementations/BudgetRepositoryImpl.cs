using GestionnaireDepenses.Models;
using GestionnaireDepenses.Repositories.Interfaces;
using GestionnaireDepenses.Data;

namespace GestionnaireDepenses.Repositories.Implementations
{
    public class BudgetRepositoryImpl : IBudgetRepository
    {
        private readonly List<Budget> _budgets = new();

        private readonly JsonFileStorage _stockage;

        private int _prochainId = 1;

        public BudgetRepositoryImpl()
        {
            _stockage = new JsonFileStorage();

            // Charger les budgets sauvegardés
            List<Budget> budgetsCharges =
                _stockage.Charger<Budget>("budgets.json");

            _budgets.AddRange(budgetsCharges);

            // Déterminer le prochain ID disponible
            if (_budgets.Count > 0)
            {
                _prochainId = _budgets.Max(b => b.Id) + 1;
            }
        }

        public Budget Ajouter(Budget budget)
        {
            budget.Id = _prochainId++;

            _budgets.Add(budget);

            // Sauvegarder les budgets
            _stockage.Sauvegarder("budgets.json", _budgets);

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

            // Sauvegarder les modifications
            _stockage.Sauvegarder("budgets.json", _budgets);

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

            // Sauvegarder après la suppression
            _stockage.Sauvegarder("budgets.json", _budgets);

            return true;
        }
    }
}