using NotesService.Notes;

var builder = WebApplication.CreateBuilder(args);

// Issuer, audience and signing keys bind from Authentication:Schemes:Bearer,
// which `dotnet user-jwts` fills in for Development.
builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    // Keep JWT claim names as issued, so the user ID is in "sub".
    options.MapInboundClaims = false;
});
builder.Services.AddAuthorization();

var app = builder.Build();

app.MapNoteEndpoints();

app.Run();
