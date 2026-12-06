# docker-hello-api

Exemple du cours Docker : petite API web .NET 10 conteneurisée avec un Dockerfile multi-stage.

## Routes

| Route | Rôle |
|---|---|
| `GET /` | message de bienvenue |
| `GET /health` | état de l'application |
| `GET /info` | nom d'hôte, système, runtime |
| `GET /stagiaires` | lit la table `stagiaires` de PostgreSQL (ADO.NET / Npgsql) |
| `GET /csv` | lit `stagiaires.csv` dans le dossier de données |
| `POST /csv?nom=...&ville=...` | ajoute une ligne au CSV |

## Configuration (variables d'environnement)

| Variable | Rôle | Défaut |
|---|---|---|
| `ConnectionStrings__Default` | chaîne de connexion PostgreSQL (le `__` remplace `:` dans `ConnectionStrings:Default`) | aucune : `/stagiaires` répond 503 |
| `DATA_DIR` | dossier contenant `stagiaires.csv` | `/data` |

Exemple de chaîne : `Host=db;Username=postgres;Password=secret;Database=postgres`.

## Lancer

```powershell
docker build -t hello-api:1.0 .
docker run -d --rm --name api -p 8082:8080 hello-api:1.0
curl.exe http://localhost:8082/info
```

Le SDK .NET n'est pas nécessaire sur le poste : la compilation se fait dans le build.

## Données

`data/stagiaires.csv` est un exemple de fichier à monter avec un bind mount (il est exclu de l'image par `.dockerignore`). Voir le chapitre 4 du cours.

## Versions

Un tag `chapitre-N` marque l'état attendu à la fin de chaque chapitre du cours.
