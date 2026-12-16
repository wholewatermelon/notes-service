namespace NotesService.Notes;

/// <summary>Rules for a note's title and body, shared by create and update.</summary>
public static class NoteValidation
{
    /// <summary>Returns errors keyed by JSON field name; empty when the input is valid.</summary>
    public static Dictionary<string, string[]> Validate(string? title, string? body)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(title))
        {
            errors["title"] = ["Title is required."];
        }

        return errors;
    }
}
