namespace NotesService.Notes;

/// <summary>Rules for a note's title and body, shared by create and update.</summary>
public static class NoteValidation
{
    public const int TitleMaxLength = 200;
    public const int BodyMaxLength = 10_000;

    /// <summary>Returns errors keyed by JSON field name; empty when the input is valid.</summary>
    public static Dictionary<string, string[]> Validate(string? title, string? body)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(title))
        {
            errors["title"] = ["Title is required."];
        }
        else if (title.Length > TitleMaxLength)
        {
            errors["title"] = [$"Title must be at most {TitleMaxLength} characters."];
        }

        if (body?.Length > BodyMaxLength)
        {
            errors["body"] = [$"Body must be at most {BodyMaxLength} characters."];
        }

        return errors;
    }
}
