# docker-hello-api

Exemple du cours Docker (chapitre 3) : petite API web .NET 10 conteneurisée avec un Dockerfile multi-stage.

Routes : `/`, `/health`, `/info`.

```powershell
docker build -t hello-api:1.0 .
docker run -d --rm --name api -p 8082:8080 hello-api:1.0
curl.exe http://localhost:8082/info
```

Le SDK .NET n'est pas nécessaire sur le poste : la compilation se fait dans le build.
