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

## Scope

### In scope
- Notes CRUD: title, body, author, team, created/updated timestamps
- Team sharing: a note belongs to one team. Members can read it once published; only the author can edit it
- JWT bearer authentication (tokens issued outside the service)
- Optimistic concurrency on edits with ETag / If-Match
- SQLite persistence with EF Core

### Out of scope (README "what I'd change with more time" candidates)
- Login, registration and token issuing
- Search, filtering, pagination and tags
- Sharing a note across teams
- **Team editing of published notes, with each edit creating a draft (top v2 feature)**
- OpenAPI polish

## Design choices to write up (fill in as they happen)
1.
2.
3.

## Build order
1. Setup, and 401 for unauthenticated requests
2. Create and get a note
3. Team membership checks
4. List, update and delete
5. ETag concurrency
6. Validation and edge cases
7. README
