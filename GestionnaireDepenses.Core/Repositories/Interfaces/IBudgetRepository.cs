using GestionnaireDepenses.Models;

namespace GestionnaireDepenses.Repositories.Interfaces
{
    public interface IBudgetRepository
    {
        Budget Ajouter(Budget budget);

        List<Budget> ObtenirTous();

        Budget? ObtenirParId(int id);

        Budget? ObtenirParMoisEtAnnee(int mois, int annee);

        bool Modifier(Budget budget);

        bool Supprimer(int id);
    }
}