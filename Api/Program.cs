using Api;
using Api.Database;
using Api.OpenApi;
using Domain;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDomainServices();
builder.Services.AddApiServices();

var app = builder.Build();
await app.ApplyDatabaseMigrationsAsync();

app.UseHttpsRedirection();
app.UseApiDocumentation();

app.MapControllers();

app.Run();
