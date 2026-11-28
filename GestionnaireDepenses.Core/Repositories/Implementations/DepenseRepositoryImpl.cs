using GestionnaireDepenses.Models;
using GestionnaireDepenses.Repositories.Interfaces;

namespace GestionnaireDepenses.Repositories.Implementations
{
    public class DepenseRepositoryImpl : IDepenseRepository
    {
        private readonly List<Depense> _depenses = new();

        private int _prochainId = 1;

        public Depense Ajouter(Depense depense)
        {
            depense.Id = _prochainId++;

            _depenses.Add(depense);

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

            return true;
        }
    }
}