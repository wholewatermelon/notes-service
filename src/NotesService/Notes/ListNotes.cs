namespace NotesService.Notes;

public static class ListNotes
{
    public static void MapListNotes(this RouteGroupBuilder notes) =>
        notes.MapGet("/", Handle);

    private static IResult Handle(int teamId) => TypedResults.Ok(Array.Empty<object>());
}
