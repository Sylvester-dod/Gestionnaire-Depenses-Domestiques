using System.IO;
using System.Collections.Generic;
using System.Text.Json;
namespace GestionnaireDepenses.Data
{
  public class JsonFileStorage
  {
    private readonly string _dataDirectory;
    public JsonFileStorage()
    {
        string chemin = Directory.GetCurrentDirectory();
        //Recherche la racine du depot
        while (!File.Exists(
            Path.Combine(
                chemin,
                "GestionnaireDepenses.slnx")))
        {
         DirectoryInfo? parent =
         Directory.GetParent(chemin) ;
         if (parent == null)
         {
            throw new DirectoryNotFoundException(
                "Impossible de trouver la racine du projet."
            );
         }
         chemin = parent.FullName; 
        }
        _dataDirectory = Path.Combine(chemin, "Data");
        Directory.CreateDirectory(_dataDirectory);
    }
    public List<T> Charger<T>(string nomFichier)
    {
        string cheminFichier =
        Path.Combine(_dataDirectory, nomFichier);
        if (!File.Exists(cheminFichier))
        {
            return new List<T>();
        }
        string contenu = File.ReadAllText(cheminFichier);
        List<T>? donnees=
        JsonSerializer.Deserialize<List<T>>(contenu);
        return donnees ?? new List<T>();
    }
    public void Sauvegarder<T>(
        string nomFichier,
        List<T> donnees)
        {
            string cheminFichier=
            Path.Combine(_dataDirectory, nomFichier);
            JsonSerializerOptions options = new 
            JsonSerializerOptions
            {
                WriteIndented = true
            };
            string contenu=
            JsonSerializer.Serialize(donnees, options);
            File.WriteAllText(cheminFichier, contenu);
        }
  }  
}
