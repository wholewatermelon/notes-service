using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using NotesService.Data;
using NotesService.Notes;

var builder = WebApplication.CreateBuilder(args);

// Issuer, audience and signing keys bind from Authentication:Schemes:Bearer,
// which `dotnet user-jwts` fills in for Development.
builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    // Keep JWT claim names as issued, so the user ID is in "sub".
    options.MapInboundClaims = false;

    // Every endpoint needs the user ID, so a token without "sub" is rejected as 401 here
    // rather than failing later inside an endpoint.
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = context =>
        {
            if (context.Principal?.FindFirst("sub") is null)
            {
                context.Fail("The token has no 'sub' claim.");
            }

            return Task.CompletedTask;
        },
    };
});
builder.Services.AddAuthorization();

// Every error response, including bare ones like 401, gets a ProblemDetails body.
builder.Services.AddProblemDetails();

// Enums travel as lowercase names ("draft", "published"). Numbers are rejected on input, so a
// client can't depend on the enum's order.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false)));

// The connection string is read when the context is created, so tests can override it.
builder.Services.AddDbContext<NotesDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Notes")));

var app = builder.Build();

// No migrations in v1: create the schema and sample data on first run.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<NotesDbContext>().Database.EnsureCreated();
}

// Before authentication, so the 401 challenge passes through it and gets a body.
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapNoteEndpoints();

app.Run();
