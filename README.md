# LocalisationApp / Map

Petit projet WPF utilisant GMap.NET pour afficher une carte et un marqueur.

**But du projet**
- Démontrer l'intégration de `GMap.NET.WindowsPresentation` dans une application WPF.
- Charger une clé d'API Google Maps depuis un fichier `.env` et afficher une position par défaut.

**Prérequis**
- .NET SDK (le projet cible `net7.0-windows`)
- Windows (WPF)
- Une clé API Google Maps si vous souhaitez utiliser le fournisseur Google (facultatif pour les autres providers)

**Fichiers importants**
- `MainWindow.xaml` / `MainWindow.xaml.cs` : interface et initialisation de la carte.
- `App.xaml.cs` : chargeur minimal de variables depuis `.env` au démarrage.
- `.env.example` : modèle pour créer votre `.env` local (ne pas committer de vraies clés).

**Configurer la clé d'API (localement)**
1. Copier `.env.example` en `.env` à la racine du projet.
2. Remplacer `GMAP_API_KEY=YOUR_GOOGLE_MAPS_API_KEY_HERE` par votre clé réelle.

Exemple (PowerShell):
```powershell
# Remplacer YOUR_KEY_HERE par votre clé réelle
(Get-Content .env) -replace 'GMAP_API_KEY=.*','GMAP_API_KEY=YOUR_KEY_HERE' | Set-Content .env
```

L'application charge automatiquement `.env` au démarrage et expose la valeur via `Environment.GetEnvironmentVariable("GMAP_API_KEY")`.

**Builder & lancer**
```powershell
dotnet build
dotnet run
```

**Notes**
- `.env` est listé dans `.gitignore` — ne commitez jamais de vraies clés.
- Si le provider Google Maps n'utilise pas la clé comme propriété publique, l'exemple essaie de l'appliquer par réflexion mais vous pouvez adapter selon la version de `GMap.NET`.

**Contribuer / Déployer**
- Pour partager la configuration non secrète, utilisez ` .env.example ` (inclus).
- Recommander: stocker les clés en production dans un secret manager (Azure Key Vault, GitHub Secrets, etc.).

**Licence**
- (à renseigner) — ajoutez votre licence si nécessaire.


# Map
