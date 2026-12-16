# notes-service

[![Tests](https://github.com/wholewatermelon/notes-service/actions/workflows/tests.yml/badge.svg)](https://github.com/wholewatermelon/notes-service/actions/workflows/tests.yml)

REST service backend for a note-taking app that teams use and share.

People own their notes. A new note is a private draft, and its author decides when to publish it to their team.

**How I read the assignment:** several small teams share one service, and each team's notes stay separate. People own their notes, and choose when to share them with their team. Sharing a note with other teams is something I'd add later.

Built with .NET 10, ASP.NET Core Minimal APIs, EF Core with SQLite, and xUnit.

## Run it

You need the .NET 10 SDK. Create a token for a sample user, then start the service:

```
cd src/NotesService
dotnet user-jwts create --name alice -o token
dotnet run --launch-profile http
```

Create a note (bash; replace `<token>`):

```
curl -X POST http://localhost:5213/teams/1/notes \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{"title":"Standup notes","body":"First version"}'
```

Creating the first token adds local JWT settings to `NotesService.csproj` and `appsettings.Development.json`. The signing key stays outside the repo.

The sample users are **alice** and **bob** in team 1, and **carol** in team 2. Notes are stored in `src/NotesService/notes.db`, which is created on first run.

To see the main behavior in action, use the Postman collection: [Try the API with Postman](docs/postman.md).

## Test it

From the repo root:

```
dotnet test
```

The tests send HTTP requests to the real app, with signed JWTs and a temporary SQLite database. GitHub also runs them on every push to `main`.

## API

| Request | Success | Errors |
|---|---|---|
| `POST /teams/{teamId}/notes` | 201, created as a draft | 400, 404 |
| `GET /teams/{teamId}/notes` | 200, published notes plus your own drafts. Add `?search=text` to search titles and bodies | 404 |
| `GET /teams/{teamId}/notes/{id}` | 200 | 404 |
| `PUT /teams/{teamId}/notes/{id}` | 200; replaces title, body and status | 400, 403, 404 |
| `DELETE /teams/{teamId}/notes/{id}` | 204 | 403, 404 |

- **401** means the token is missing or invalid.
- **404** means the note or team doesn't exist, or you aren't allowed to know that it does: someone else's draft, or a team you aren't in.
- **403** means you can see the note but didn't write it, so you can't change it.
- To publish or unpublish, send `"status": "published"` or `"status": "draft"` in a `PUT`.

## Design choices

### 1. Ownership, with draft and published notes

I wanted people to own their notes and still share them with their team. Each note has a status: the author alone sees a draft, and the whole team can read a published note. Only the author can edit, publish or delete it.

The visibility rule lives in one query (`NoteVisibility.cs`) that every endpoint reading or changing an existing note starts from, so one endpoint can't forget it and leak a draft.

**Tradeoff:** teammates can't edit a published note. I'd ultimately like them to, with each edit creating a draft, but that involves too much syncing for the time I had. There's also only one copy of each note, so the author's edits to a published note are visible right away.

### 2. SQLite instead of in-memory storage

Notes should survive a restart, and in-memory didn't seem like a good permanent decision. SQLite stores them in a file, with no database server to install.

**Tradeoff:** it took more setup than in-memory, and SQLite allows only one write at a time. The schema is created at startup without migrations, so changing the model means deleting the local database.

### 3. JWT instead of a user ID header

A plain `X-User-Id` header would be quicker to build and try, but anyone could impersonate someone else by changing it. JWTs are closer to the industry standard, and I've used them with OAuth, and with Amazon Cognito in my side projects.

**Tradeoff:** you need to create a token before you can call the API. The service only checks tokens. It doesn't issue them, so there's no login.

## What I'd change with more time

1. **Team editing.** Teammates could edit a published note, with each edit creating a draft. This needs separate draft and published versions, and conflict protection (ETag / If-Match) so people don't overwrite each other.
2. **A production database.** SQLite allows one write at a time and keeps its data in a local file, so it wouldn't suit several copies of the service. I'd move to PostgreSQL or SQL Server, with migrations. I considered a document database, because notes look like documents, but who can see a note depends on relationships between users, teams and notes, which suits a relational database. I'd reconsider if notes became rich, nested content.
3. **`PATCH` for partial edits.** `PUT` replaces the whole note and requires the status, so a client can't unpublish a note by forgetting to send it.
4. **Sharing a note with other teams.** Each note belongs to one team for now. This would change the rule that decides who can see a note, so I'd want time to test it carefully.
5. **Pagination and better search.** The list returns every match. Search only finds the text as it's typed, so I'd move to full-text search as teams collect more notes.
6. **Login and team management.** I'd use an identity provider, such as Amazon Cognito, to handle login and issue the tokens, instead of building that into the service. Teams and members are sample data for now, so they'd need endpoints to manage them.

### Before production

A security scan found no vulnerabilities, but I'd do these before a real deployment:

- Serve it over HTTPS only, and limit `AllowedHosts` to the real host name.
- Refuse to start if the JWT settings are missing. Today the service starts and rejects every token.
- Lower the request size limit from the 30 MB default, and add rate limiting.
- Move to a production database (item 2 above) with backups. Today the data is in one local file.
- Make sure clients escape note text when they display it. The API stores and returns it exactly as sent.

## How I worked

I worked test first and directed AI agents, with every code change reviewed before it was merged. The tests kept the agents in check, and you have to understand what you're building to write them. The commit history shows the failing test before the code for most behaviors.

- [`DECISIONS.md`](DECISIONS.md): every decision, and why
- [`PLAN.md`](PLAN.md): scope and build order
- [`CLAUDE.md`](CLAUDE.md): the rules the agents followed
