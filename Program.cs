using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Bonjour depuis un conteneur !");

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/info", () => new
{
    hostname = Environment.MachineName,
    os = System.Runtime.InteropServices.RuntimeInformation.OSDescription,
    runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
    environment = app.Environment.EnvironmentName,
});

// Lit la table "stagiaires" avec ADO.NET (Npgsql).
// La chaîne de connexion vient de la configuration ASP.NET : la variable
// d'environnement ConnectionStrings__Default (le double _ remplace le ":" de
// ConnectionStrings:Default) ou, à défaut, appsettings.json.
app.MapGet("/stagiaires", async (IConfiguration config) =>
{
    var connectionString = config.GetConnectionString("Default");
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        return Results.Problem(
            "Chaîne de connexion absente : définissez la variable d'environnement ConnectionStrings__Default.",
            statusCode: 503);
    }

    try
    {
        var noms = new List<string>();

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("SELECT nom FROM stagiaires ORDER BY nom", connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            noms.Add(reader.GetString(0));
        }

        return Results.Ok(noms);
    }
    catch (NpgsqlException ex)
    {
        return Results.Problem($"Base inaccessible ou requête en erreur : {ex.Message}", statusCode: 503);
    }
});

// Lit et écrit un fichier CSV dans un dossier de données.
// Le dossier vient de la variable d'environnement DATA_DIR (par défaut /data) :
// c'est ce chemin que l'on monte avec un volume ou un bind mount.
var dataDir = Environment.GetEnvironmentVariable("DATA_DIR") ?? "/data";
var csvPath = Path.Combine(dataDir, "stagiaires.csv");

app.MapGet("/csv", () =>
{
    if (!File.Exists(csvPath))
    {
        return Results.Ok(new List<Stagiaire>());
    }

    var stagiaires = File.ReadLines(csvPath)
        .Skip(1) // en-tête
        .Where(ligne => !string.IsNullOrWhiteSpace(ligne))
        .Select(ligne => ligne.Split(','))
        .Select(c => new Stagiaire(c[0], c.Length > 1 ? c[1] : ""))
        .ToList();

    return Results.Ok(stagiaires);
});

// Ajout : POST /csv?nom=Dora&ville=Mons
app.MapPost("/csv", (string nom, string ville) =>
{
    char[] interdits = [',', '\r', '\n'];
    if (nom.IndexOfAny(interdits) >= 0 || ville.IndexOfAny(interdits) >= 0)
    {
        return Results.BadRequest("Les virgules et retours à la ligne sont interdits.");
    }

    try
    {
        Directory.CreateDirectory(dataDir);
        if (!File.Exists(csvPath))
        {
            File.WriteAllText(csvPath, "nom,ville" + Environment.NewLine);
        }

        File.AppendAllText(csvPath, $"{nom},{ville}{Environment.NewLine}");
        return Results.Created("/csv", new Stagiaire(nom, ville));
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
        return Results.Problem($"Écriture impossible dans {dataDir} : {ex.Message}", statusCode: 503);
    }
});

app.Run();

record Stagiaire(string Nom, string Ville);
