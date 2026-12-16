# PLAN.md — notes-service

## Assignment
- Build a **notetaking backend** that teams use and share.
- Users capture their notes and work with them.
- The service must be a **REST service**.
- **The candidate makes all decisions and decides what is in scope.**

## Grading criteria
1. **Clarity**: readable code, clear API, clear docs.
2. **Correctness**: it works, and the tests prove it.
3. **Tradeoffs**: choices are deliberate, explained and justified.

## Deliverables
- [ ] GitHub repo link with all code and tests (https://github.com/wholewatermelon/notes-service)
- [ ] README containing:
  - [ ] How to build, run and test
  - [ ] **2–3 design choices** that took the most time, with the tradeoffs
  - [ ] **What I'd change with more time**
- [ ] Commit history. It comes with the repo automatically; just don't squash or rewrite history. Small TDD commits (`test:` / `feat:` / `refactor:`) make the process visible.

## Time
- Deadline: **01:35 MST (2026-12-16)**. At 22:49 there was 2h46m left.

## Scope (to be decided by me)
_Areas to decide as in or out. Nothing is in scope until I mark it._

- Notes CRUD (create, read, list, update, delete)
- Teams, and how notes are shared within or across teams
- Users and identity (real auth vs. a simulated user, for example an `X-User-Id` header)
- Authorization (who can read or edit which notes)
- Note fields (title, body, tags, timestamps, author)
- Search, filtering and pagination on list endpoints
- Concurrency on edits (for example, ETag / If-Match vs. last write wins)
- Persistence (in-memory vs. SQLite/EF Core)
- API docs (OpenAPI/Swagger)

### In scope
-

### Out of scope (README "what I'd change with more time" candidates)
-

## Design choices to write up (fill in as they happen)
1.
2.
3.

## Build order
_Filled in once scope is decided._
