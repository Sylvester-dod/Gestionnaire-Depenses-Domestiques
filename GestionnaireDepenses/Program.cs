using GestionnaireDepenses.Repositories.Implementations;
using GestionnaireDepenses.Repositories.Interfaces;
using GestionnaireDepenses.Services.Implementations;
using GestionnaireDepenses.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. CONFIGURATION DES SERVICES
// ==========================================

// Permet à ASP.NET Core d'utiliser les Controllers.
builder.Services.AddControllers();

// ==========================================
// 2. ENREGISTREMENT DES REPOSITORY
// ==========================================

builder.Services.AddSingleton<IDepenseRepository, DepenseRepositoryImpl>();

builder.Services.AddSingleton<IFactureRepository, FactureRepositoryImpl>();

builder.Services.AddSingleton<IBudgetRepository, BudgetRepositoryImpl>();

// ==========================================
// 3. ENREGISTREMENT DES SERVICES
// ==========================================

builder.Services.AddScoped<IDepenseService, DepenseServiceImpl>();

builder.Services.AddScoped<IFactureService, FactureServiceImpl>();

builder.Services.AddScoped<IBudgetService, BudgetServiceImpl>();

// ==========================================
// 4. CONSTRUCTION DE L'APPLICATION
// ==========================================

var app = builder.Build();

// ==========================================
// 5. CONFIGURATION DES ROUTES
// ==========================================

app.MapControllers();

// ==========================================
// 6. DEMARRAGE DE L'APPLICATION
// ==========================================

app.Run();