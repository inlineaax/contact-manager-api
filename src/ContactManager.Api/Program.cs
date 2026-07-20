using System.Text.Json.Serialization;
using ContactManager.Api.Middleware;
using ContactManager.Application.Abstractions;
using ContactManager.Application.Contacts.Services;
using ContactManager.Infrastructure;
using ContactManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Contact Manager API",
        Version = "v1",
        Description =
            "API REST para criação, edição, consulta, listagem, " +
            "ativação, desativação e exclusão de contatos."
    });

    var xmlDocumentationFile =
        $"{typeof(Program).Assembly.GetName().Name}.xml";

    var xmlDocumentationPath = Path.Combine(
        AppContext.BaseDirectory,
        xmlDocumentationFile);

    options.IncludeXmlComments(xmlDocumentationPath);
});

builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ContactDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseHttpsRedirection();
app.MapControllers();
await app.RunAsync();

public partial class Program
{
}
