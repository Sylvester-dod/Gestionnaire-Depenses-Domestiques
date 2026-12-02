using GestionnaireDepenses.Models;
using GestionnaireDepenses.Repositories.Interfaces;
using GestionnaireDepenses.Data;

namespace GestionnaireDepenses.Repositories.Implementations
{
    public class DepenseRepositoryImpl : IDepenseRepository
    {
        private readonly List<Depense> _depenses = new();

        private readonly JsonFileStorage _stockage;

        private int _prochainId = 1;

        public DepenseRepositoryImpl()
        {
            _stockage = new JsonFileStorage();

            // Charger les dépenses sauvegardées
            List<Depense> depensesChargees =
                _stockage.Charger<Depense>("depenses.json");

            _depenses.AddRange(depensesChargees);

            // Déterminer le prochain ID disponible
            if (_depenses.Count > 0)
            {
                _prochainId = _depenses.Max(d => d.Id) + 1;
            }
        }

        public Depense Ajouter(Depense depense)
        {
            depense.Id = _prochainId++;

            _depenses.Add(depense);

            // Sauvegarder les dépenses
            _stockage.Sauvegarder("depenses.json", _depenses);

            return depense;
        }

        public List<Depense> ObtenirToutes()
        {
            return _depenses.ToList();
        }

        public Depense? ObtenirParId(int id)
        {
            return _depenses.FirstOrDefault(d => d.Id == id);
        }

        public bool Modifier(Depense depense)
        {
            Depense? depenseExistante = ObtenirParId(depense.Id);

            if (depenseExistante == null)
            {
                return false;
            }

            depenseExistante.Libelle = depense.Libelle;
            depenseExistante.Montant = depense.Montant;
            depenseExistante.Categorie = depense.Categorie;
            depenseExistante.Date = depense.Date;
            depenseExistante.FactureId = depense.FactureId;

            // Sauvegarder les modifications
            _stockage.Sauvegarder("depenses.json", _depenses);

            return true;
        }

        public bool Supprimer(int id)
        {
            Depense? depense = ObtenirParId(id);

            if (depense == null)
            {
                return false;
            }

            _depenses.Remove(depense);

            // Sauvegarder après la suppression
            _stockage.Sauvegarder("depenses.json", _depenses);

            return true;
        }
    }
}