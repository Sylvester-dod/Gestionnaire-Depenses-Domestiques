namespace GestionnaireDepenses.ConsoleApp.Views
{
    public class MenuPrincipal
    {
        private readonly DepenseView _depenseView;
        private readonly FactureView _factureView;
        private readonly BudgetView _budgetView;

        public MenuPrincipal(
            DepenseView depenseView,
            FactureView factureView,
            BudgetView budgetView)
        {
            _depenseView = depenseView;
            _factureView = factureView;
            _budgetView = budgetView;
        }

        public void Demarrer()
        {
            bool continuer = true;

            while (continuer)
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("   GESTIONNAIRE DE DEPENSES");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Gestion des dépenses");
                Console.WriteLine("2. Gestion des factures");
                Console.WriteLine("3. Gestion du budget");
                Console.WriteLine("0. Quitter");
                Console.Write("\nVotre choix : ");

                string? choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        _depenseView.AfficherMenu();
                        break;

                    case "2":
                        _factureView.AfficherMenu();
                        break;

                    case "3":
                        _budgetView.AfficherMenu();
                        break;

                    case "0":
                        continuer = false;
                        break;

                    default:
                        Console.WriteLine("Choix invalide.");
                        Console.ReadKey();
                        break;
                }
            }

            Console.WriteLine("Merci d'avoir utilisé l'application.");
        }
    }
}