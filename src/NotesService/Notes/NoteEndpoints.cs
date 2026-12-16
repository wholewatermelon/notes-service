namespace NotesService.Notes;

public static class NoteEndpoints
{
    /// <summary>
    /// Maps every note endpoint under /teams/{teamId}/notes. Each endpoint lives in its own file
    /// and registers itself on the group with one line here.
    /// </summary>
    public static IEndpointRouteBuilder MapNoteEndpoints(this IEndpointRouteBuilder app)
    {
        var notes = app.MapGroup("/teams/{teamId:int}/notes")
            .RequireAuthorization()
            .AddEndpointFilter<TeamMembershipFilter>();

        notes.MapListNotes();
        notes.MapCreateNote();
        notes.MapGetNote();
        notes.MapDeleteNote();
        notes.MapUpdateNote();

        return app;
    }
}
