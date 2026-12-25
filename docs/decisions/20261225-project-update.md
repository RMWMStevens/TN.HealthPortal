# Project update

Source: the cleanup and the modernization of this demo project. Only the owner's decisions are here.

## 1. How much may this update change?

**Decision:** as little as possible, while the project looks slightly better on the site and the README is true; no rewrite (Roel, 2026-12-25). Framework upgrades are allowed, but not in the first run. Technical improvements are offered to the owner, not built unasked.

**Alternatives:** not recorded, to fill in with the owner.

**Why:** "I want to change as little as possible, while still achieving my stated goal." **Undo:** easy, a later update can do more.

## 2. In how many steps?

**Decision:** two pull requests, first the cleanup, then the modernization once the first is merged (Roel, 2026-12-25).

**Alternatives:** not recorded, to fill in with the owner.

**Why:** not recorded. **Undo:** easy, nothing depends on it.

## 3. Which settings does the app start with?

**Decision:** a local database, and its own login key at each start (Roel, 2026-12-25; also the advice).

**Alternatives**
- **Local database, own key at each start (chosen):** no settings to fill in; a restart ends every login, and a login lasts 10 minutes anyway.
- Local database, key in user secrets (a .NET settings file outside the project): logins survive a restart, but everyone first runs a command.
- Both in user secrets: the least in the project, but two commands before the app does anything.

**Why:** Roel gave no reason; the advice was that someone who tries it has no settings to fill in. **Undo:** easy, a key that is set is used.

## 4. What does the header show?

**Decision:** the Topigs Norsvin logo, as it does now (Roel, 2026-12-25; the advice was the mark).

**Alternatives**
- **Keep the logo (chosen):** no change; it is a trademark of the company, and its pink part does not show on the pink header.
- The mark from the pictures on roelstevens.dev, a white cross with "HealthPortal": the same look as the site.
- Only the name TN.HealthPortal, as text: no picture, but other than the pictures on the site.

**Why:** Roel gave no reason. **Undo:** easy, one picture.
