# Decisions

Decisions I made, and why. "Tradeoffs discussed" are points raised while deciding, not necessarily my reason.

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
- **Why:** it's closer to the industry standard, and it's what I'm used to from work and side projects.
- **Tradeoffs discussed:** callers can't impersonate someone by editing a header, but reviewers must generate a token to try the API.

## 5. AI agents build, with code review on every change
- **Decision:** Claude acts as product manager and delegates pieces to subagents that follow `CLAUDE.md`. Every change is code reviewed by Claude or another agent. I approve the plan before work starts.
- **Why:** _to confirm_

## 6. Only the original author can edit a note
- **Decision:** individuals own their notes. Teammates can read a published note but not edit it.
- **Why:** I'd ultimately like teammates to edit published notes, with each edit creating a draft, but that involves too much syncing for the time available.
- **v2 / if time allowed:** team editing of published notes through drafts.

## Proposed, not yet confirmed by me
- **Draft and published status:** new notes are drafts only the author can see. The author publishes them to the team and can unpublish them.
- **Author only:** publishing and deleting are also limited to the author.
- **No edit conflict protection (ETag) in v1:** only one person can edit a note, so the remaining risk is one author on two devices, where the last save wins. Team editing in v2 would need it.
- **Non-members get 404, not 403:** the API doesn't reveal which teams exist.
- **Teams and members are sample data:** no endpoints to manage them.
- **Out of scope:** login and token issuing, search, filtering, pagination, tags, and sharing a note across teams.
