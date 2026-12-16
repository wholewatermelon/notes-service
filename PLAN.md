# PLAN.md — notes-service

## Assignment
- Build the backend for a note-taking service "used and shared amongst several small teams".
- Users need somewhere to capture and work with their notes.
- How I read this: several teams share one service, and each team's notes stay separate (`DECISIONS.md`, decision 21).
- The service must be a **REST service**.
- **The candidate makes all decisions and decides what is in scope.**

## Grading criteria
1. **Clarity**: readable code, clear API, clear docs.
2. **Correctness**: it works, and the tests prove it.
3. **Tradeoffs**: choices are deliberate, explained and justified.

## Deliverables
- [x] GitHub repo link with all code and tests (https://github.com/wholewatermelon/notes-service)
- [x] README containing:
  - [x] How to build, run and test
  - [x] Link to `docs/postman.md` (how to try the API), committed with the collection once it's tested
  - [x] **2–3 design choices** that took the most time, with the tradeoffs
  - [x] **What I'd change with more time**
- [x] Commit history. It comes with the repo automatically; just don't squash or rewrite history. Small TDD commits (`test:` / `feat:` / `refactor:`) make the process visible.

## Time
- Deadline: **01:35 MST (2026-12-16)**. At 22:49 there was 2h46m left.

## Scope

### In scope
- Notes CRUD: title, body, author, team, created/updated timestamps
- Team sharing: a note belongs to one team. Members can read it once published; only the author can edit it
- JWT bearer authentication (tokens issued outside the service)
- Draft and published status: drafts are visible only to the author
- SQLite persistence with EF Core
- Search by title and body (added after the first plan)

### Out of scope (README "what I'd change with more time" candidates)
- Login, registration and token issuing
- Filtering, pagination and tags
- Sharing a note across teams
- Optimistic concurrency with ETag / If-Match (needed for team editing)
- Separate draft and published versions of one note
- `PATCH` endpoint for partial edits
- **Team editing of published notes, with each edit creating a draft (top v2 feature)**
- OpenAPI polish

## Design choices written up in the README
1. Ownership, with draft and published notes
2. SQLite instead of in-memory storage
3. JWT instead of a user ID header

## API
All routes need a valid JWT, or they return 401. Non-members of the team get 404. Errors use `ProblemDetails`.

| Request | Success | Main errors |
|---|---|---|
| `POST /teams/{teamId}/notes` | 201 + Location, created as a draft | 400 |
| `GET /teams/{teamId}/notes` | 200, published notes plus the caller's own drafts; `?search=text` matches title or body | |
| `GET /teams/{teamId}/notes/{id}` | 200 | 404 if missing or someone else's draft |
| `PUT /teams/{teamId}/notes/{id}` | 200; updates title, body and status (`draft` or `published`) | 400, 403 if not the author, 404 |
| `DELETE /teams/{teamId}/notes/{id}` | 204 | 403 if not the author, 404 |

## Build order
Subagents build each piece test first, following `CLAUDE.md`. Every change is reviewed before it's merged, and commits aren't squashed.

| # | Piece | Builder | Reviewer |
|---|---|---|---|
| 1 | Foundation: JWT, database, sample teams, test setup | Opus | Claude (lead) |
| 2 | Create and read a note, including draft visibility | Opus | Claude (lead) |
| 3 | List and delete (parallel with 4) | Sonnet | Claude (lead) |
| 4 | Edit and publish (parallel with 3) | Sonnet | Claude (lead) |
| 5 | Final check of the whole service | Claude (lead) fixes | New Opus agent |
| 6 | Security scan | Claude (lead) fixes | Another Opus agent |
| 7 | README | Claude (lead) | Me |
| 8 | Search (added after the first plan) | Sonnet | Claude (lead) |
