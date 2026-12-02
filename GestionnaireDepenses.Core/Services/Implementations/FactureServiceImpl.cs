using GestionnaireDepenses.Models;
using GestionnaireDepenses.Repositories.Interfaces;
using GestionnaireDepenses.Services.Interfaces;

namespace GestionnaireDepenses.Services.Implementations
{
    public class FactureServiceImpl : IFactureService
    {
        private readonly IFactureRepository _factureRepository;
        private readonly IDepenseRepository _depenseRepository;

        public FactureServiceImpl(
            IFactureRepository factureRepository,
            IDepenseRepository depenseRepository)
        {
            _factureRepository = factureRepository;
            _depenseRepository = depenseRepository;
        }

        public Facture Ajouter(Facture facture)
        {
            if (facture == null)
            {
                throw new ArgumentNullException(nameof(facture));
            }

            if (string.IsNullOrWhiteSpace(facture.Libelle))
            {
                throw new ArgumentException("Le libellé est obligatoire.");
            }

            if (string.IsNullOrWhiteSpace(facture.Fournisseur))
            {
                throw new ArgumentException("Le fournisseur est obligatoire.");
            }

            if (facture.Montant <= 0)
            {
                throw new ArgumentException("Le montant doit être supérieur à zéro.");
            }

            if (facture.DateEcheance.Date < facture.DateEmission.Date)
            {
                throw new ArgumentException(
                    "La date d'échéance ne peut pas précéder la date d'émission."
                );
            }

            facture.EstPayee = false;
            facture.DatePaiement = null;

            return _factureRepository.Ajouter(facture);
        }

        public List<Facture> ObtenirToutes()
        {
            return _factureRepository.ObtenirToutes();
        }

        public Facture? ObtenirParId(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Identifiant invalide.");
            }

            return _factureRepository.ObtenirParId(id);
        }

        public bool Modifier(Facture facture)
        {
            if (facture == null)
            {
                throw new ArgumentNullException(nameof(facture));
            }

            Facture? factureExistante =
                _factureRepository.ObtenirParId(facture.Id);

            if (factureExistante == null)
            {
                return false;
            }

            if (factureExistante.EstPayee)
            {
                throw new InvalidOperationException(
                    "Une facture payée ne peut pas être modifiée."
                );
            }

            if (string.IsNullOrWhiteSpace(facture.Libelle))
            {
                throw new ArgumentException("Le libellé est obligatoire.");
            }

            if (facture.Montant <= 0)
            {
                throw new ArgumentException("Le montant doit être supérieur à zéro.");
            }

            if (facture.DateEcheance.Date < facture.DateEmission.Date)
            {
                throw new ArgumentException(
                    "La date d'échéance ne peut pas précéder la date d'émission."
                );
            }

            facture.EstPayee = false;
            facture.DatePaiement = null;

            return _factureRepository.Modifier(facture);
        }

        public bool Supprimer(int id)
        {
            Facture? facture = _factureRepository.ObtenirParId(id);

            if (facture == null)
            {
                return false;
            }

            if (facture.EstPayee)
            {
                throw new InvalidOperationException(
                    "Une facture payée ne peut pas être supprimée."
                );
            }

            return _factureRepository.Supprimer(id);
        }

        public bool MarquerPayee(int id)
{
    Facture? facture = _factureRepository.ObtenirParId(id);

    if (facture == null)
    {
        return false;
    }

    // Vérifier si une dépense liée à cette facture existe déjà.
    Depense? depenseExistante = _depenseRepository
        .ObtenirToutes()
        .FirstOrDefault(d => d.FactureId == facture.Id);

    // Si la facture n'est pas encore payée,
    // la marquer comme payée.
    if (!facture.EstPayee)
    {
        facture.EstPayee = true;
        facture.DatePaiement = DateTime.Today;

        bool factureModifiee =
            _factureRepository.Modifier(facture);

        if (!factureModifiee)
        {
            return false;
        }
    }

    // Si la dépense existe déjà, ne pas en créer une autre.
    if (depenseExistante != null)
    {
        return true;
    }

    // Créer la dépense uniquement si elle n'existe pas.
    Depense depense = new Depense
    {
        Libelle = facture.Libelle,
        Montant = facture.Montant,
        Categorie = facture.Categorie,
        Date = facture.DatePaiement ?? DateTime.Today,
        FactureId = facture.Id
    };

    _depenseRepository.Ajouter(depense);

    return true;
}

        public List<Facture> ObtenirFacturesImpayees()
        {
            return _factureRepository.ObtenirToutes()
                .Where(f => !f.EstPayee)
                .ToList();
        }

        public List<Facture> ObtenirFacturesEnRetard()
        {
            return _factureRepository.ObtenirToutes()
                .Where(f => !f.EstPayee &&
                            f.DateEcheance.Date < DateTime.Today)
                .ToList();
        }

        public List<Facture> Rechercher(string recherche)
        {
            if (string.IsNullOrWhiteSpace(recherche))
            {
                return ObtenirToutes();
            }

            recherche = recherche.Trim().ToLower();

            return _factureRepository.ObtenirToutes()
                .Where(f =>
                    f.Libelle.ToLower().Contains(recherche) ||
                    f.Fournisseur.ToLower().Contains(recherche) ||
                    f.Categorie.ToLower().Contains(recherche) ||
                    f.Montant.ToString().Contains(recherche))
                .ToList();
        }
    }
}