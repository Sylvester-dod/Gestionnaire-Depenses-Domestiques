using GestionnaireDepenses.Repositories.Implementations;
using GestionnaireDepenses.Services.Implementations;
using GestionnaireDepenses.ConsoleApp.Views;

// ==========================================
// 1. CREATION DES REPOSITORY
// ==========================================

var depenseRepository = new DepenseRepositoryImpl();

var factureRepository = new FactureRepositoryImpl();

var budgetRepository = new BudgetRepositoryImpl();

// ==========================================
// 2. CREATION DES SERVICES
// ==========================================

var depenseService =
    new DepenseServiceImpl(depenseRepository);

var factureService =
    new FactureServiceImpl(
        factureRepository,
        depenseRepository
    );

var budgetService =
    new BudgetServiceImpl(
        budgetRepository,
        depenseRepository
    );

// ==========================================
// 3. CREATION DES VIEWS
// ==========================================

var depenseView = new DepenseView(depenseService);

var factureView = new FactureView(factureService);

var budgetView = new BudgetView(budgetService);

// ==========================================
// 4. CREATION DU MENU PRINCIPAL
// ==========================================

var menuPrincipal = new MenuPrincipal(
    depenseView,
    factureView,
    budgetView
);

// ==========================================
// 5. DEMARRAGE
// ==========================================

menuPrincipal.Demarrer();