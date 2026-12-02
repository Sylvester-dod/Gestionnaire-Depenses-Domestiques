using GestionnaireDepenses.Models;
using GestionnaireDepenses.Repositories.Interfaces;
using GestionnaireDepenses.Data;

namespace GestionnaireDepenses.Repositories.Implementations
{
    public class FactureRepositoryImpl : IFactureRepository
    {
        private readonly List<Facture> _factures = new();

        private readonly JsonFileStorage _stockage;

        private int _prochainId = 1;

        public FactureRepositoryImpl()
        {
            _stockage = new JsonFileStorage();

            // Charger les factures sauvegardées
            List<Facture> facturesChargees =
                _stockage.Charger<Facture>("factures.json");

            _factures.AddRange(facturesChargees);

            // Déterminer le prochain ID disponible
            if (_factures.Count > 0)
            {
                _prochainId = _factures.Max(f => f.Id) + 1;
            }
        }

        public Facture Ajouter(Facture facture)
        {
            facture.Id = _prochainId++;

            _factures.Add(facture);

            // Sauvegarder les factures
            _stockage.Sauvegarder("factures.json", _factures);

            return facture;
        }

        public List<Facture> ObtenirToutes()
        {
            return _factures.ToList();
        }

        public Facture? ObtenirParId(int id)
        {
            return _factures.FirstOrDefault(f => f.Id == id);
        }

        public bool Modifier(Facture facture)
        {
            Facture? factureExistante = ObtenirParId(facture.Id);

            if (factureExistante == null)
            {
                return false;
            }

            factureExistante.Libelle = facture.Libelle;
            factureExistante.Fournisseur = facture.Fournisseur;
            factureExistante.Montant = facture.Montant;
            factureExistante.Categorie = facture.Categorie;
            factureExistante.DateEmission = facture.DateEmission;
            factureExistante.DateEcheance = facture.DateEcheance;
            factureExistante.EstPayee = facture.EstPayee;
            factureExistante.DatePaiement = facture.DatePaiement;

            // Sauvegarder les modifications
            _stockage.Sauvegarder("factures.json", _factures);

            return true;
        }

        public bool Supprimer(int id)
        {
            Facture? facture = ObtenirParId(id);

            if (facture == null)
            {
                return false;
            }

            _factures.Remove(facture);

            // Sauvegarder après la suppression
            _stockage.Sauvegarder("factures.json", _factures);

            return true;
        }
    }
}