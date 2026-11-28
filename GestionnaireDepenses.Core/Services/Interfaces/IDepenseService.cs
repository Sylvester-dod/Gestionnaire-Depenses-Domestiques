using GestionnaireDepenses.Models;

namespace GestionnaireDepenses.Services.Interfaces
{
    public interface IDepenseService
    {
        Depense Ajouter(Depense depense);

        List<Depense> ObtenirToutes();

        Depense? ObtenirParId(int id);

        bool Modifier(Depense depense);

        bool Supprimer(int id);

        List<Depense> Rechercher(string recherche);

        List<Depense> ObtenirParCategorie(string categorie);

        List<Depense> ObtenirParPeriode(DateTime debut, DateTime fin);
    }
}