using GestionnaireDepenses.Models;
using GestionnaireDepenses.Services.Interfaces;

namespace GestionnaireDepenses.ConsoleApp.Views
{
    public class FactureView
    {
        private readonly IFactureService _factureService;

        public FactureView(IFactureService factureService)
        {
            _factureService = factureService;
        }

        public void AfficherMenu()
        {
            bool continuer = true;

            while (continuer)
            {
                Console.Clear();

                Console.WriteLine("===== GESTION DES FACTURES =====");
                Console.WriteLine("1. Ajouter une facture");
                Console.WriteLine("2. Afficher toutes les factures");
                Console.WriteLine("3. Consulter une facture");
                Console.WriteLine("4. Marquer une facture comme payée");
                Console.WriteLine("5. Afficher les factures impayées");
                Console.WriteLine("6. Afficher les factures en retard");
                Console.WriteLine("7. Rechercher une facture");
                Console.WriteLine("0. Retour");
                Console.Write("\nVotre choix : ");

                string? choix = Console.ReadLine();

                try
                {
                    switch (choix)
                    {
                        case "1":
                            Ajouter();
                            break;

                        case "2":
                            AfficherToutes();
                            break;

                        case "3":
                            Consulter();
                            break;

                        case "4":
                            MarquerPayee();
                            break;

                        case "5":
                            AfficherImpayees();
                            break;

                        case "6":
                            AfficherEnRetard();
                            break;

                        case "7":
                            Rechercher();
                            break;

                        case "0":
                            continuer = false;
                            break;

                        default:
                            Console.WriteLine("Choix invalide.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nErreur : {ex.Message}");
                }

                if (continuer)
                {
                    Console.WriteLine("\nAppuyez sur une touche pour continuer...");
                    Console.ReadKey();
                }
            }
        }

        private void Ajouter()
        {
            Console.Clear();
            Console.WriteLine("===== AJOUTER UNE FACTURE =====");

            Facture facture = new Facture
            {
                Libelle = LireTexte("Libellé : "),
                Fournisseur = LireTexte("Fournisseur : "),
                Montant = LireMontant("Montant : "),
                Categorie = LireTexte("Catégorie : "),
                DateEmission = LireDate("Date d'émission (yyyy-MM-dd) : "),
                DateEcheance = LireDate("Date d'échéance (yyyy-MM-dd) : ")
            };

            _factureService.Ajouter(facture);

            Console.WriteLine("\nFacture ajoutée avec succès.");
        }

        private void AfficherToutes()
        {
            Console.Clear();
            Console.WriteLine("===== LISTE DES FACTURES =====");

            List<Facture> factures =
                _factureService.ObtenirToutes();

            if (factures.Count == 0)
            {
                Console.WriteLine("Aucune facture enregistrée.");
                return;
            }

            AfficherListe(factures);
        }

        private void Consulter()
        {
            Console.Clear();
            Console.WriteLine("===== CONSULTER UNE FACTURE =====");

            List<Facture> factures =
                _factureService.ObtenirToutes();

            if (factures.Count == 0)
            {
                Console.WriteLine("Aucune facture enregistrée.");
                return;
            }

            AfficherListe(factures);

            int id = LireEntier("\nID de la facture : ");

            Facture? facture = _factureService.ObtenirParId(id);

            if (facture == null)
            {
                Console.WriteLine("Facture introuvable.");
                return;
            }

            Console.WriteLine("\n--- DETAILS ---");
            Console.WriteLine($"ID : {facture.Id}");
            Console.WriteLine($"Libellé : {facture.Libelle}");
            Console.WriteLine($"Fournisseur : {facture.Fournisseur}");
            Console.WriteLine($"Montant : {facture.Montant} FCFA");
            Console.WriteLine($"Catégorie : {facture.Categorie}");
            Console.WriteLine($"Date d'émission : {facture.DateEmission:yyyy-MM-dd}");
            Console.WriteLine($"Échéance : {facture.DateEcheance:yyyy-MM-dd}");
            Console.WriteLine($"Payée : {(facture.EstPayee ? "Oui" : "Non")}");
            Console.WriteLine($"Date de paiement : {facture.DatePaiement?.ToString("yyyy-MM-dd") ?? "Non payée"}");
        }

        private void MarquerPayee()
        {
            Console.Clear();
            Console.WriteLine("===== PAIEMENT D'UNE FACTURE =====");

            List<Facture> factures =
                _factureService.ObtenirToutes();

            if (factures.Count == 0)
            {
                Console.WriteLine("Aucune facture enregistrée.");
                return;
            }

            AfficherListe(factures);

            int id = LireEntier("\nID de la facture à payer : ");

            Facture? facture = _factureService.ObtenirParId(id);

            if (facture == null)
            {
                Console.WriteLine("Facture introuvable.");
                return;
            }

            if (facture.EstPayee)
            {
                Console.WriteLine("Cette facture est déjà payée.");
                return;
            }

            bool resultat = _factureService.MarquerPayee(id);

            Console.WriteLine(resultat
                ? "Facture payée. La dépense correspondante a été créée."
                : "Paiement impossible.");
        }

        private void AfficherImpayees()
        {
            Console.Clear();
            Console.WriteLine("===== FACTURES IMPAYEES =====");

            List<Facture> factures =
                _factureService.ObtenirFacturesImpayees();

            if (factures.Count == 0)
            {
                Console.WriteLine("Aucune facture impayée.");
                return;
            }

            AfficherListe(factures);
        }

        private void AfficherEnRetard()
        {
            Console.Clear();
            Console.WriteLine("===== FACTURES EN RETARD =====");

            List<Facture> factures =
                _factureService.ObtenirFacturesEnRetard();

            if (factures.Count == 0)
            {
                Console.WriteLine("Aucune facture en retard.");
                return;
            }

            AfficherListe(factures);
        }

        private void Rechercher()
        {
            Console.Clear();
            Console.WriteLine("===== RECHERCHER UNE FACTURE =====");

            string recherche = LireTexte("Mot-clé : ");

            List<Facture> resultats =
                _factureService.Rechercher(recherche);

            if (resultats.Count == 0)
            {
                Console.WriteLine("Aucun résultat.");
                return;
            }

            AfficherListe(resultats);
        }

        private void AfficherListe(List<Facture> factures)
        {
            Console.WriteLine();

            foreach (Facture facture in factures)
            {
                Console.WriteLine(
                    $"ID : {facture.Id} | " +
                    $"{facture.Libelle} | " +
                    $"{facture.Fournisseur} | " +
                    $"{facture.Montant} FCFA | " +
                    $"Échéance : {facture.DateEcheance:yyyy-MM-dd} | " +
                    $"{(facture.EstPayee ? "Payée" : "Impayée")}"
                );
            }
        }

        private string LireTexte(string message)
        {
            string? valeur;

            do
            {
                Console.Write(message);
                valeur = Console.ReadLine();

            } while (string.IsNullOrWhiteSpace(valeur));

            return valeur.Trim();
        }

        private decimal LireMontant(string message)
        {
            decimal montant;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out montant)
                    && montant > 0)
                {
                    return montant;
                }

                Console.WriteLine("Montant invalide.");
            }
        }

        private int LireEntier(string message)
        {
            int valeur;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out valeur)
                    && valeur > 0)
                {
                    return valeur;
                }

                Console.WriteLine("Identifiant invalide.");
            }
        }

        private DateTime LireDate(string message)
        {
            DateTime date;

            while (true)
            {
                Console.Write(message);

                if (DateTime.TryParse(Console.ReadLine(), out date))
                {
                    return date;
                }

                Console.WriteLine("Date invalide.");
            }
        }
    }
}