using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 1. Charger explicitement le fichier ocelot.json depuis la racine du projet
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// 2. Ajouter les services Ocelot au conteneur DI
builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

// 3. Activer le middleware Ocelot pour intercepter et router les requêtes
await app.UseOcelot();

app.Run();