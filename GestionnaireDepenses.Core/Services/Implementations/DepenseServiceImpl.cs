using GestionnaireDepenses.Models;
using GestionnaireDepenses.Repositories.Interfaces;
using GestionnaireDepenses.Services.Interfaces;

namespace GestionnaireDepenses.Services.Implementations
{
    public class DepenseServiceImpl : IDepenseService
    {
        private readonly IDepenseRepository _depenseRepository;

        public DepenseServiceImpl(IDepenseRepository depenseRepository)
        {
            _depenseRepository = depenseRepository;
        }

        public Depense Ajouter(Depense depense)
        {
            if (depense == null)
            {
                throw new ArgumentNullException(nameof(depense));
            }

            if (string.IsNullOrWhiteSpace(depense.Libelle))
            {
                throw new ArgumentException("Le libellé est obligatoire.");
            }

            if (depense.Montant <= 0)
            {
                throw new ArgumentException("Le montant doit être supérieur à zéro.");
            }

            if (string.IsNullOrWhiteSpace(depense.Categorie))
            {
                throw new ArgumentException("La catégorie est obligatoire.");
            }

            return _depenseRepository.Ajouter(depense);
        }

        public List<Depense> ObtenirToutes()
        {
            return _depenseRepository.ObtenirToutes();
        }

        public Depense? ObtenirParId(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("L'identifiant doit être positif.");
            }

            return _depenseRepository.ObtenirParId(id);
        }

        public bool Modifier(Depense depense)
{
    if (depense == null)
    {
        throw new ArgumentNullException(nameof(depense));
    }

    if (depense.Id <= 0)
    {
        throw new ArgumentException("Identifiant invalide.");
    }

    // Vérifier que la dépense existe
    Depense? depenseExistante =
        _depenseRepository.ObtenirParId(depense.Id);

    if (depenseExistante == null)
    {
        return false;
    }

    // Empêcher la modification directe d'une dépense
    // générée automatiquement par une facture payée.
    if (depenseExistante.FactureId != null)
    {
        throw new InvalidOperationException(
            "Cette dépense provient d'une facture payée. " +
            "Elle ne peut pas être modifiée directement."
        );
    }

    if (string.IsNullOrWhiteSpace(depense.Libelle))
    {
        throw new ArgumentException("Le libellé est obligatoire.");
    }

    if (depense.Montant <= 0)
    {
        throw new ArgumentException(
            "Le montant doit être supérieur à zéro."
        );
    }

    if (string.IsNullOrWhiteSpace(depense.Categorie))
    {
        throw new ArgumentException("La catégorie est obligatoire.");
    }

    // Une dépense manuelle ne doit pas être associée
    // artificiellement à une facture.
    depense.FactureId = null;

    return _depenseRepository.Modifier(depense);
}

        public bool Supprimer(int id)
        {
            Depense? depense = _depenseRepository.ObtenirParId(id);

            if (depense == null)
            {
                return false;
            }

            if (depense.FactureId != null)
            {
                throw new InvalidOperationException(
                    "Cette dépense provient d'une facture payée. " +
                    "Elle ne peut pas être supprimée directement."
                );
            }

            return _depenseRepository.Supprimer(id);
        }

        public List<Depense> Rechercher(string recherche)
        {
            if (string.IsNullOrWhiteSpace(recherche))
            {
                return ObtenirToutes();
            }

            recherche = recherche.Trim();

            return _depenseRepository.ObtenirToutes()
                .Where(d =>
                    d.Libelle.Contains(recherche,StringComparison.OrdinalIgnoreCase) ||
                    d.Categorie.Contains(recherche,StringComparison.OrdinalIgnoreCase) ||
                    d.Montant.ToString().Contains(recherche, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Depense> ObtenirParCategorie(string categorie)
        {
            if (string.IsNullOrWhiteSpace(categorie))
            {
                throw new ArgumentException("La catégorie est obligatoire.");
            }

            return _depenseRepository.ObtenirToutes()
                .Where(d => d.Categorie.Equals(
                    categorie,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Depense> ObtenirParPeriode(DateTime debut, DateTime fin)
        {
            if (debut > fin)
            {
                throw new ArgumentException(
                    "La date de début doit être antérieure à la date de fin."
                );
            }

            return _depenseRepository.ObtenirToutes()
                .Where(d => d.Date.Date >= debut.Date &&
                            d.Date.Date <= fin.Date)
                .ToList();
        }
    }
}