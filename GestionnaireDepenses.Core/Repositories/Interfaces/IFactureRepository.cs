using GestionnaireDepenses.Models;

namespace GestionnaireDepenses.Repositories.Interfaces
{
    public interface IFactureRepository
    {
        Facture Ajouter(Facture facture);

        List<Facture> ObtenirToutes();

        Facture? ObtenirParId(int id);

        bool Modifier(Facture facture);

        bool Supprimer(int id);
    }
}