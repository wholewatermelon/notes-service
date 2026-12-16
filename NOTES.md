# Notes

## Time
- 2026-12-15 22:45 MST: 2h50m remaining. **Deadline: 01:35 MST (2026-12-16).**

## Assumptions
Small defaults only. Decisions are in `DECISIONS.md`.
- The user ID is the JWT `sub` claim.
- Team IDs are integers (sample teams 1 and 2). Note IDs are GUIDs, so they can't be guessed by counting.
- The schema is created at startup with `EnsureCreated`, with no migrations in v1. If the model changes, delete `src/NotesService/notes.db`.
- Titles are required, up to 200 characters. Bodies can be empty, up to 10,000 characters.
- Titles are stored as sent, without trimming spaces.
- Lists show the most recently updated notes first, with ties broken by ID so the order is stable.
- Search ignores spaces around the text. An empty search returns the normal list, and so does one starting with a null character (`%00`), because SQLite cuts the text off there. It still only returns notes the person can see.
- If another request deletes a note during an edit or delete, the response is 404.
- Timestamps are UTC `DateTime`, because EF Core can't sort `DateTimeOffset` in SQLite.

## Nice to have (deliberately skipped)
See "Out of scope" in `PLAN.md`.
