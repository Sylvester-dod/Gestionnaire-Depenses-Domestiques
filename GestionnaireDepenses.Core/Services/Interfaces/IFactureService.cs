using GestionnaireDepenses.Models;

namespace GestionnaireDepenses.Services.Interfaces
{
    public interface IFactureService
    {
        Facture Ajouter(Facture facture);

        List<Facture> ObtenirToutes();

        Facture? ObtenirParId(int id);

        bool Modifier(Facture facture);

        bool Supprimer(int id);

        bool MarquerPayee(int id);

        List<Facture> ObtenirFacturesImpayees();

        List<Facture> ObtenirFacturesEnRetard();

        List<Facture> Rechercher(string recherche);
    }
}