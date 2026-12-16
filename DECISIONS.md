# Decisions

Decisions I made, and why. "Tradeoffs discussed" are points raised while deciding, not necessarily my reason.

## 1. Test-driven development
- **Decision:** write each test first, see it fail, then write the code to make it pass.
- **Why:** _to confirm_

## 2. .NET
- **Decision:** .NET 10, over Python or Node.
- **Why:** I'm much more familiar with .NET, and time is limited (3 hours).

## 3. SQLite for storage
- **Decision:** SQLite through EF Core, over in-memory storage.
- **Why:** _to confirm_
- **Tradeoffs discussed:** notes survive a restart and there's no server to install, but it takes more setup than in-memory.

## 4. JWT for identity
- **Decision:** JWT bearer tokens, over a plain `X-User-Id` header.
- **Why:** _to confirm_
- **Tradeoffs discussed:** callers can't impersonate someone by editing a header, but reviewers must generate a token to try the API.

## Proposed, not yet confirmed by me
- **Team sharing:** a note belongs to one team, and any member can read and edit it.
- **Optimistic concurrency:** ETag / If-Match, so teammates can't silently overwrite each other's edits.
- **Out of scope:** login and token issuing, search, filtering, pagination, tags, and sharing a note across teams.
