using GestionnaireDepenses.Models;

namespace GestionnaireDepenses.Services.Interfaces
{
    public interface IBudgetService
    {
        Budget ConfigurerBudget(Budget budget);

        Budget? ObtenirBudget(int mois, int annee);

        decimal CalculerTotalDepenses(int mois, int annee);

        decimal CalculerSolde(int mois, int annee);

        decimal CalculerPourcentageUtilise(int mois, int annee);

        string ObtenirAlerteBudget(int mois, int annee);
    }
}