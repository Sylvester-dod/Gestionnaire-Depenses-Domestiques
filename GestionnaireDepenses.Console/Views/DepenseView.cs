using GestionnaireDepenses.Models;
using GestionnaireDepenses.Services.Interfaces;

namespace GestionnaireDepenses.ConsoleApp.Views
{
    public class DepenseView
    {
        private readonly IDepenseService _depenseService;

        public DepenseView(IDepenseService depenseService)
        {
            _depenseService = depenseService;
        }

        public void AfficherMenu()
        {
            bool continuer = true;

            while (continuer)
            {
                Console.Clear();

                Console.WriteLine("===== GESTION DES DEPENSES =====");
                Console.WriteLine("1. Ajouter une dépense");
                Console.WriteLine("2. Afficher toutes les dépenses");
                Console.WriteLine("3. Consulter une dépense");
                Console.WriteLine("4. Modifier une dépense");
                Console.WriteLine("5. Supprimer une dépense");
                Console.WriteLine("6. Rechercher une dépense");
                Console.WriteLine("7. Filtrer par catégorie");
                Console.WriteLine("8. Filtrer par période");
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
                            Modifier();
                            break;

                        case "5":
                            Supprimer();
                            break;

                        case "6":
                            Rechercher();
                            break;

                        case "7":
                            FiltrerParCategorie();
                            break;

                        case "8":
                            FiltrerParPeriode();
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
            Console.WriteLine("===== AJOUTER UNE DEPENSE =====");

            Depense depense = new Depense
            {
                Libelle = LireTexte("Libellé : "),
                Montant = LireMontant("Montant : "),
                Categorie = LireTexte("Catégorie : "),
                Date = LireDate("Date (yyyy-MM-dd) : ")
            };

            _depenseService.Ajouter(depense);

            Console.WriteLine("\nDépense ajoutée avec succès.");
        }

        private void AfficherToutes()
        {
            Console.Clear();
            Console.WriteLine("===== LISTE DES DEPENSES =====");

            List<Depense> depenses = _depenseService.ObtenirToutes();

            if (depenses.Count == 0)
            {
                Console.WriteLine("Aucune dépense enregistrée.");
                return;
            }

            AfficherListe(depenses);
        }

        private void Consulter()
        {
            Console.Clear();
            Console.WriteLine("===== CONSULTER UNE DEPENSE =====");

            List<Depense> depenses = _depenseService.ObtenirToutes();

            if (depenses.Count == 0)
            {
                Console.WriteLine("Aucune dépense enregistrée.");
                return;
            }

            AfficherListe(depenses);

            int id = LireEntier("\nID de la dépense : ");

            Depense? depense = _depenseService.ObtenirParId(id);

            if (depense == null)
            {
                Console.WriteLine("Dépense introuvable.");
                return;
            }

            Console.WriteLine("\n--- DETAILS ---");
            Console.WriteLine($"ID : {depense.Id}");
            Console.WriteLine($"Libellé : {depense.Libelle}");
            Console.WriteLine($"Montant : {depense.Montant} FCFA");
            Console.WriteLine($"Catégorie : {depense.Categorie}");
            Console.WriteLine($"Date : {depense.Date:yyyy-MM-dd}");
            Console.WriteLine($"Facture liée : {depense.FactureId?.ToString() ?? "Aucune"}");
        }

        private void Modifier()
        {
            Console.Clear();
            Console.WriteLine("===== MODIFIER UNE DEPENSE =====");

            List<Depense> depenses = _depenseService.ObtenirToutes();

            if (depenses.Count == 0)
            {
                Console.WriteLine("Aucune dépense enregistrée.");
                return;
            }

            AfficherListe(depenses);

            int id = LireEntier("\nID de la dépense à modifier : ");

            Depense? depense = _depenseService.ObtenirParId(id);

            if (depense == null)
            {
                Console.WriteLine("Dépense introuvable.");
                return;
            }

            if (depense.FactureId != null)
            {
                Console.WriteLine(
                    "Cette dépense provient d'une facture payée. " +
                    "Elle ne peut pas être modifiée directement."
                );
                return;
            }

            Console.WriteLine("\nSaisissez les nouvelles informations.");

            depense.Libelle = LireTexte("Nouveau libellé : ");
            depense.Montant = LireMontant("Nouveau montant : ");
            depense.Categorie = LireTexte("Nouvelle catégorie : ");
            depense.Date = LireDate("Nouvelle date (yyyy-MM-dd) : ");

            bool resultat = _depenseService.Modifier(depense);

            Console.WriteLine(resultat
                ? "Dépense modifiée avec succès."
                : "Modification impossible.");
        }

        private void Supprimer()
        {
            Console.Clear();
            Console.WriteLine("===== SUPPRIMER UNE DEPENSE =====");

            List<Depense> depenses = _depenseService.ObtenirToutes();

            if (depenses.Count == 0)
            {
                Console.WriteLine("Aucune dépense enregistrée.");
                return;
            }

            AfficherListe(depenses);

            int id = LireEntier("\nID de la dépense à supprimer : ");

            Depense? depense = _depenseService.ObtenirParId(id);

            if (depense == null)
            {
                Console.WriteLine("Dépense introuvable.");
                return;
            }

            Console.Write("Confirmer la suppression ? (O/N) : ");

            string? confirmation = Console.ReadLine();

            if (confirmation?.ToUpper() != "O")
            {
                Console.WriteLine("Suppression annulée.");
                return;
            }

            bool resultat = _depenseService.Supprimer(id);

            Console.WriteLine(resultat
                ? "Dépense supprimée."
                : "Suppression impossible.");
        }

        private void Rechercher()
        {
            Console.Clear();
            Console.WriteLine("===== RECHERCHER UNE DEPENSE =====");

            string recherche = LireTexte("Mot-clé : ");

            List<Depense> resultats =
                _depenseService.Rechercher(recherche);

            if (resultats.Count == 0)
            {
                Console.WriteLine("Aucun résultat.");
                return;
            }

            AfficherListe(resultats);
        }

        private void FiltrerParCategorie()
        {
            Console.Clear();
            Console.WriteLine("===== FILTRER PAR CATEGORIE =====");

            string categorie = LireTexte("Catégorie : ");

            List<Depense> resultats =
                _depenseService.ObtenirParCategorie(categorie);

            if (resultats.Count == 0)
            {
                Console.WriteLine("Aucune dépense dans cette catégorie.");
                return;
            }

            AfficherListe(resultats);
        }

        private void FiltrerParPeriode()
        {
            Console.Clear();
            Console.WriteLine("===== FILTRER PAR PERIODE =====");

            DateTime debut = LireDate("Date de début (yyyy-MM-dd) : ");
            DateTime fin = LireDate("Date de fin (yyyy-MM-dd) : ");

            List<Depense> resultats =
                _depenseService.ObtenirParPeriode(debut, fin);

            if (resultats.Count == 0)
            {
                Console.WriteLine("Aucune dépense pour cette période.");
                return;
            }

            AfficherListe(resultats);
        }

        private void AfficherListe(List<Depense> depenses)
        {
            Console.WriteLine();

            foreach (Depense depense in depenses)
            {
                Console.WriteLine(
                    $"ID : {depense.Id} | " +
                    $"{depense.Libelle} | " +
                    $"{depense.Montant} FCFA | " +
                    $"{depense.Categorie} | " +
                    $"{depense.Date:yyyy-MM-dd}"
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