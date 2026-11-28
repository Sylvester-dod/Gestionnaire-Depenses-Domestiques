namespace GestionnaireDepenses.Models
{
    public class Depense
    {
        public int Id { get; set; }

        public string Libelle { get; set; } = string.Empty;

        public decimal Montant { get; set; }

        public string Categorie { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        // Identifiant de la facture à l'origine de la dépense.
        // Null signifie que la dépense a été ajoutée manuellement.
        public int? FactureId { get; set; }
    }
}