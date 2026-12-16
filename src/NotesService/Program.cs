using NotesService.Notes;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapNoteEndpoints();

app.Run();
