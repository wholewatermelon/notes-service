# CLAUDE.md — notes-service coding challenge

REST service backend for a note-taking app. **Timed challenge: deadline is 01:35 MST (2026-12-16).** See `PLAN.md` for scope, `DECISIONS.md` for decisions and `NOTES.md` for the time log.

## TDD (strict, non-negotiable)
- **Red → Green → Refactor.** Write the test first, run it, and **show it failing for the right reason** before writing any production code.
- Write the minimum code to pass, then refactor while all tests stay green.
- One behavior per cycle. Run the full suite before saying anything is done.
- Never change a test just to make it pass. If a test looks wrong, say so and agree on it first.
- Show the failing and passing test output in the conversation.

## Speed and decisions
- Prefer the simplest conventional solution. When a choice comes up, give **one recommendation with a one-line reason**, not a list of options.
- The user makes all scope and design decisions: bring those to them with a recommendation. Use sensible defaults for trivial ones (naming, file layout), and log each assumption in `NOTES.md` when it's made.
- Log every decision the user makes in `DECISIONS.md` with their reason. If they didn't give one, ask; never invent it.
- Ambiguity: state the assumption and keep going. Only block on things that would mean redoing work.
- No extras: no speculative abstractions, extra layers or unrequested features. Put deliberately skipped ideas in the "Nice to have" list in `NOTES.md`.
- Small steps: one test or change at a time, and no large multi-file rewrites without checking first.
- If a test fails unexpectedly twice, stop and ask. Don't thrash.
- Keep explanations short.
- No new NuGet packages without asking.

## Tech defaults (override if the challenge says otherwise)
- .NET 10, ASP.NET Core Minimal API, xUnit.
- Integration tests on endpoints via `WebApplicationFactory`; unit tests for the logic.
- SQLite via EF Core, using `DbContext` directly (no repository wrapper). Tests use a temporary SQLite database.
- JWT bearer authentication; local tokens via `dotnet user-jwts`.
- Layout: `src/NotesService`, `tests/NotesService.Tests`, `NotesService.slnx`.
- Commands: `dotnet build`, `dotnet test`.

## API quality
- Validate input at the boundary. Correct status codes: 200, 201 + Location on create, 204, 400 for bad input, 404 for missing.
- Consistent error responses using `ProblemDetails`.
- Clear names and small methods. Comment only where the *why* isn't obvious.

## Test conventions
- Names: `MethodOrEndpoint_Scenario_ExpectedResult`.
- Arrange / Act / Assert, one logical assert per test.
- Happy path first, then edge cases (empty or missing fields, not found, invalid IDs) as time allows.

## Git
- Commit after each green cycle. Prefixes: `test:` (red), `feat:` (green), `refactor:`, `docs:`, `chore:`.
- Build and tests must be green at the end of every cycle so there's always something submittable.

## Timebox (deadline 01:35)
- ~23:00: setup done (solution, projects, first failing test).
- ~01:00: core features done.
- 01:00–01:20: edge cases and cleanup.
- 01:20–01:35: README (how to run, assumptions, next steps) and final check.
- Mention the time remaining at each checkpoint.

## Definition of done
- [ ] All tests pass (`dotnet test`)
- [ ] Build has no warnings
- [ ] README explains how to build, run and test
- [ ] `DECISIONS.md` and `NOTES.md` are up to date
- [ ] Final commit pushed or handed in
