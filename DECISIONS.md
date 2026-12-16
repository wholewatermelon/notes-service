# Decisions

Decisions I made, and why. "Tradeoffs discussed" are points raised while deciding, not necessarily my reason.

| Topic | Decisions |
|---|---|
| Language | 2 |
| Framework | 17 |
| Schema | 7, 18 |
| Endpoints | 10, 14, 19 |
| Storage | 3, 15 |
| Identity | 4 |
| How I read the assignment | 21 |
| In scope | 20, 22 |
| Out of scope | 9, 12 |
| How the work was done | 1, 5 |

## 1. Test-driven development
- **Decision:** write each test first, see it fail, then write the code to make it pass.
- **Why:** it keeps the AI agents in check and makes sure the right thing is being built. You have to understand what you're building to write the tests.

## 2. .NET
- **Decision:** .NET 10, over Python or Node.
- **Why:** I'm much more familiar with .NET, and time is limited (3 hours).

## 3. SQLite for storage
- **Decision:** SQLite through EF Core, over in-memory storage.
- **Why:** notes should survive a restart, and in-memory isn't a good permanent decision.
- **Tradeoffs discussed:** notes survive a restart and there's no server to install, but it takes more setup than in-memory.

## 4. JWT for identity
- **Decision:** JWT bearer tokens, over a plain `X-User-Id` header.
- **Why:** it's closer to the industry standard, and I've used it with OAuth, and with Amazon Cognito in my side projects.
- **Tradeoffs discussed:** callers can't impersonate someone by editing a header, but reviewers must generate a token to try the API.

## 5. AI agents build, with code review on every change
- **Decision:** Claude acts as product manager and delegates pieces to subagents that follow `CLAUDE.md`. Every change is code reviewed by Claude or another agent. I approve the plan before work starts.
- **Why:**
  - Less expensive agents can do the more trivial work. That's a better use of tokens, and I don't want to run out during a time crunch.
  - Frequent code checks keep the work from veering off course.
  - I work the same way at my job.

## 6. Only the original author can edit a note
- **Decision:** individuals own their notes. Teammates can read a published note but not edit it.
- **Why:** I'd ultimately like teammates to edit published notes, with each edit creating a draft, but that involves too much syncing for the time available.
- **v2 / if time allowed:** team editing of published notes through drafts.

## Approved with the v1 plan
I approved these as proposed. The reasons are the ones given in the proposal.

### 7. Notes have a draft or published status
- **Decision:** new notes are drafts only the author can see. The author can publish them to the team, and unpublish them.
- **Why:** individuals own their notes but can still share them. It's in v1 because every read has to respect visibility, so adding it later risks leaking a draft.
- **Tradeoff:** there's one copy of each note, so edits to a published note are visible to the team immediately.

### 8. Only the author can publish or delete a note
- **Why:** it follows from individual ownership.

### 9. No edit conflict protection (ETag / If-Match) in v1
- **Why:** only the author can edit, so teammates can't overwrite each other.
- **Tradeoff:** if one author edits on two devices, the last save wins. Team editing in v2 would need this protection.

### 10. Non-members get 404, not 403
- **Why:** the API doesn't reveal which teams exist. Teammates also get 404 for someone else's draft. They get 403 if they try to change a published note they can already see.

### 11. Teams and members are sample data
- **Why:** it keeps the time for notes. There are no endpoints to manage teams.

### 12. Out of scope for v1
- Login and token issuing, filtering, pagination, tags, and sharing a note across teams.
- **Why:** limited time (3 hours).

### 13. Pin the vulnerable transitive package
- **Decision:** reference a patched `Microsoft.Bcl.Cryptography` directly.
- **Why:** the build reported a high severity vulnerability in 10.0.2, which another package pulls in.

## 14. An edit must include the note's status
- **Decision:** `PUT` replaces the whole note, so a request without a status gets a 400 error.
- **Why:** a client that forgets the status can't unpublish a note by accident. The mistake shows up immediately, and nothing changes.
- **Alternatives considered:** defaulting to draft (a typo fix could hide a published note from the team), or keeping the current status (`PUT` would then replace some fields but not others).
- **Tradeoff:** clients must always send the status, even to change only the title.
- **v2:** a separate `PATCH` endpoint for partial edits, where fields that aren't sent stay as they are.

## 15. Stay relational for a production database (v2)
- **Decision:** move from SQLite to PostgreSQL or SQL Server, with migrations, before a real deployment.
- **Why:** SQLite allows one write at a time and keeps its data in a local file, so it wouldn't suit several copies of the service. Who can see a note depends on relationships between users, teams and notes, which suits a relational database.
- **Alternative considered:** a document database, such as DynamoDB or MongoDB, because notes look like documents and their structure could change freely. It would mean redesigning the data model and queries, while a relational move mostly means changing the EF Core provider and adding migrations.
- **I'd reconsider if:** notes became rich, nested content, or the service outgrew a single relational database.

## 16. When someone leaves a team
- **v1 behavior:** access follows current team membership, checked on every request, so someone who leaves loses access right away, including to their own notes there. Their published notes stay readable by the team, but nobody can change them. Their drafts stay stored, but nobody can see them. Notes don't move when someone joins another team.
- **Why it's acceptable for now:** v1 has no endpoints for joining or leaving a team, so it can't come up through the API.
- **Decision for v2, published notes:** team editing (decision 6) lets any teammate keep a former member's note up to date, so a team admin role may not be needed.
- **Decision for v2, drafts:** they stay private to the author, even after the author leaves.
- **Still open for v2:** whether teammates can also unpublish or delete a former member's note, and how former members reach their drafts.

## Technical design
Claude proposed these details while building the approved plan, along with the reasons.

### 17. Framework: ASP.NET Core Minimal API, EF Core and xUnit
- **Minimal API, over controllers:** five endpoints don't need the extra structure. Each endpoint has its own file, so it's easy to find and read.
- **EF Core, used directly:** it already works as a data access layer, so a repository wrapper would add code without much benefit. The tests use a real SQLite database, so nothing needs faking.
- **xUnit with `WebApplicationFactory`:** tests send real HTTP requests through sign-in checks, routing and the database, so they check what a client would see.
- **Tradeoff:** endpoints depend directly on EF Core. Moving away from it would mean changing each one.

### 18. Schema: teams, team members and notes

| Table | Columns |
|---|---|
| `Teams` | ID, name |
| `TeamMembers` | team ID and user ID, which together are the key |
| `Notes` | ID, team ID, author ID, title, body, status, created and updated times |

- **Membership has its own table:** a person can be in several teams, and one lookup answers "is this person in this team?".
- **Each note belongs to one team:** it's the simplest model that supports team sharing.
- **There's no users table:** users come from whoever issues the JWT, so the service only stores the ID from the token. **Tradeoff:** it can't show names or check that an author still exists.
- **Note IDs are GUIDs:** they can't be guessed by counting.
- **Status is a column, stored as text:** it's readable in the database, and there's no second table to keep in sync. Separate draft and published versions are left for v2.

### 19. Endpoints: five REST routes under `/teams/{teamId}/notes`
- **Decision:** create, list, read, update and delete, using the standard HTTP methods and status codes. `PLAN.md` has the full table.
- **The team is in the URL:** every note belongs to a team, so the sign-in and membership checks are applied once to the whole group, and a new endpoint can't forget them.
- **Publishing is part of `PUT`:** status is a field on the note, so it doesn't need its own endpoint. **Tradeoff:** a separate publish endpoint would be more explicit, and wouldn't need the title and body to be sent again.
- **Errors use `ProblemDetails`:** it's a standard format, so clients can handle every error the same way.

### 20. In scope for v1
- Creating, reading, listing, updating and deleting notes
- Sharing notes with a team through draft and published status
- Checking JWTs, team membership and note ownership
- Storage that survives a restart
- **Why:** this is the smallest version that covers the assignment: people capture and work with their own notes, and share them with their team. Keeping it small left time for tests, reviews and a security scan.

## Added after the v1 plan

### 21. How I read the assignment
- **Decision:** "used and shared amongst several small teams" means several teams share one service. Each team's notes stay separate.
- **Why:** the sentence describes the service as shared, and the next one says users work with "their notes".
- **Other reading considered:** sharing a note with other teams. It's left for later, because it changes the rule that decides who can see a note, which is the riskiest code to change late.

### 22. Search on the notes list
- **Decision:** `GET /teams/{teamId}/notes?search=text` finds notes whose title or body contains the text. It was out of scope in the original plan.
- **Why:** the assignment says people need to "work with" their notes, and that includes finding them.
- **How it stays safe:** it filters the existing list, so the same rule still hides teammates' drafts and other teams' notes.
- **Tradeoff:** it only finds the text as it's typed, and checks every note the person can see, which is fine for small teams. It ignores case for English letters only, because of how SQLite compares text. Full-text search would be the next step.
