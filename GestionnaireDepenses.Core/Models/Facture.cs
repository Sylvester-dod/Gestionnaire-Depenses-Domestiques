namespace GestionnaireDepenses.Models
{
    public class Facture
    {
        public int Id { get; set; }

        public string Libelle { get; set; } = string.Empty;

        public string Fournisseur { get; set; } = string.Empty;

        public decimal Montant { get; set; }

        public string Categorie { get; set; } = string.Empty;

        public DateTime DateEmission { get; set; }

        public DateTime DateEcheance { get; set; }

        public bool EstPayee { get; set; }

        public DateTime? DatePaiement { get; set; }
    }
}