using GestionnaireDepenses.Models;
using GestionnaireDepenses.Services.Interfaces;

namespace GestionnaireDepenses.ConsoleApp.Views
{
    public class BudgetView
    {
        private readonly IBudgetService _budgetService;

        public BudgetView(IBudgetService budgetService)
        {
            _budgetService = budgetService;
        }

        public void AfficherMenu()
        {
            bool continuer = true;

            while (continuer)
            {
                Console.Clear();

                Console.WriteLine("===== GESTION DU BUDGET =====");
                Console.WriteLine("1. Configurer un budget");
                Console.WriteLine("2. Consulter un budget");
                Console.WriteLine("3. Afficher les statistiques mensuelles");
                Console.WriteLine("0. Retour");
                Console.Write("\nVotre choix : ");

                string? choix = Console.ReadLine();

                try
                {
                    switch (choix)
                    {
                        case "1":
                            ConfigurerBudget();
                            break;

                        case "2":
                            ConsulterBudget();
                            break;

                        case "3":
                            AfficherStatistiques();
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

        private void ConfigurerBudget()
        {
            Console.Clear();
            Console.WriteLine("===== CONFIGURER UN BUDGET =====");

            int mois = LireEntier("Mois (1 à 12) : ");
            int annee = LireEntier("Année : ");
            decimal montant = LireMontant("Montant du budget : ");

            Budget budget = new Budget
            {
                Mois = mois,
                Annee = annee,
                Montant = montant
            };

            _budgetService.ConfigurerBudget(budget);

            Console.WriteLine("\nBudget configuré avec succès.");
        }

        private void ConsulterBudget()
        {
            Console.Clear();
            Console.WriteLine("===== CONSULTER UN BUDGET =====");

            int mois = LireEntier("Mois : ");
            int annee = LireEntier("Année : ");

            Budget? budget = _budgetService.ObtenirBudget(mois, annee);

            if (budget == null)
            {
                Console.WriteLine("Aucun budget défini pour cette période.");
                return;
            }

            decimal total =
                _budgetService.CalculerTotalDepenses(mois, annee);

            decimal solde =
                _budgetService.CalculerSolde(mois, annee);

            decimal pourcentage =
                _budgetService.CalculerPourcentageUtilise(mois, annee);

            string alerte =
                _budgetService.ObtenirAlerteBudget(mois, annee);

            Console.WriteLine("\n--- BUDGET ---");
            Console.WriteLine($"Période : {mois}/{annee}");
            Console.WriteLine($"Budget : {budget.Montant} FCFA");
            Console.WriteLine($"Dépenses : {total} FCFA");
            Console.WriteLine($"Solde : {solde} FCFA");
            Console.WriteLine($"Budget utilisé : {pourcentage:F2}%");
            Console.WriteLine($"Alerte : {alerte}");
        }

        private void AfficherStatistiques()
        {
            Console.Clear();
            Console.WriteLine("===== STATISTIQUES MENSUELLES =====");

            int mois = LireEntier("Mois : ");
            int annee = LireEntier("Année : ");

            decimal total =
                _budgetService.CalculerTotalDepenses(mois, annee);

            decimal pourcentage =
                _budgetService.CalculerPourcentageUtilise(mois, annee);

            Console.WriteLine($"\nTotal des dépenses : {total} FCFA");
            Console.WriteLine($"Budget utilisé : {pourcentage:F2}%");
        }

        private int LireEntier(string message)
        {
            int valeur;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out valeur))
                {
                    return valeur;
                }

                Console.WriteLine("Valeur invalide.");
            }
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
    }
}