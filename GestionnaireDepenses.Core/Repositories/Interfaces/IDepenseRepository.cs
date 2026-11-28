using GestionnaireDepenses.Models;

namespace GestionnaireDepenses.Repositories.Interfaces
{
    public interface IDepenseRepository
    {
        Depense Ajouter(Depense depense);

        List<Depense> ObtenirToutes();

        Depense? ObtenirParId(int id);

        bool Modifier(Depense depense);

        bool Supprimer(int id);
    }
}