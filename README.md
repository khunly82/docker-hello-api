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

## Docker Compose

`compose.yaml` décrit la stack complète : l'API, PostgreSQL (volume `pgdata`, script `db/init.sql` qui crée et remplit la table au premier démarrage) et Adminer.

```powershell
docker compose up -d --build
curl.exe http://localhost:8082/stagiaires
```

- API : <http://localhost:8082> ; Adminer : <http://localhost:8081> (serveur `db`, utilisateur `postgres`).
- Le mot de passe de la base vaut `secret` par défaut ; pour le changer, créer un fichier `.env` contenant `DB_PASSWORD=...` (ignoré par Git).
- Arrêter et supprimer les conteneurs : `docker compose down` ; **et** les données : `docker compose down -v`.

## Sécurité

Depuis le tag `chapitre-7`, l'image s'exécute avec un **utilisateur non-root** (`USER $APP_UID`, uid 1654 dans les images ASP.NET) ; le dossier `/data` lui appartient, donc un volume nommé vide y reste inscriptible. Exemple de lancement durci :

```powershell
docker run -d --name api -p 127.0.0.1:8082:8080 -v csv-data:/data --read-only --tmpfs /tmp --cap-drop ALL --security-opt no-new-privileges hello-api:7.0
```

## CI/CD

`.github/workflows/docker.yml` (GitHub Actions) construit l'image et la publie sur le GitHub Container Registry :

| Événement | Résultat |
|---|---|
| Pull request vers `main` | l'image est **construite** (vérification), **pas publiée** |
| Push sur `main` | publiée avec les tags `sha-<commit>` et `latest` |
| Tag `v1.2.3` | publiée avec les tags `1.2.3`, `1.2` et `sha-<commit>` |

L'image est `ghcr.io/<propriétaire>/docker-hello-api`. Authentification : le `GITHUB_TOKEN` fourni par GitHub Actions (aucun secret à créer).

## Versions

Un tag `chapitre-N` marque l'état attendu à la fin de chaque chapitre du cours.
