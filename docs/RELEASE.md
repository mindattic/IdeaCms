---
layer: release
status: living
---
# IdeaCms — Release charter

> The one finish line this repo is working toward. Every open ticket in this repo sits under one of the epics
> below, and every epic is part of the milestone. Work that does not fit is out of scope until this milestone is
> reached (owner, 2026-11-27, MAT-T319).

## 1. What this is
A single-deployment Blazor CMS for .NET 10: upload a signed `.idea` package and a page, theme, plugin or component
goes live at once, with no redeploy and no app restart. It is the owner's own CMS, run as an internal app.

## 2. The milestone: IdeaCms local 1.0 {#milestone}
- **Milestone:** MS-9, "IdeaCms local 1.0"
- **Published means:** internal tool on `<Release folder>\IdeaCms\` (one flat Release build), deployed by the shared
  run menu (`run.ps1` / `run.bat`), against local SQL Server.
- **The natural stopping point:** Azure was decommissioned on 2026-11-26 (MAT-T297), so the web apps, Azure SQL,
  Blob, Key Vault and the public demo are gone. The CMS itself is feature-complete (USER_STORIES: 77 done). The
  finish line is that it builds, deploys and runs from R: against local SQL with every Azure dependency removed,
  its known visible bugs fixed, and its docs describing that reality. Nothing new is added to the product.

## 3. Done when (acceptance checks)
1. build — `IdeaCms.slnx` builds clean on main.
2. exists — `<Release folder>\IdeaCms\` holds the deployed IdeaCms.Blazor Release build.
3. signoff — the owner runs Release from the menu, signs in at `/login`, edits a page in `/admin` and uploads a `.idea`.

Also expected (reviewed by hand, not a tracked check): no Azure SQL / Key Vault / Blob default left in `src/`,
`tools/` or `infra/` (no `database.windows.net` default connection, no `infra/provision.ps1`).

## 4. Epics, in priority order
| Priority | Epic (ticket) | What it delivers | Features |
|---|---|---|---|
| 900 | IDEA-T94 Runs locally on the platform | Installed from the run menu, local SQL, no cloud code, docs as it is | IDEA-T97 Installed like every app (990), IDEA-T98 Local data store (980), IDEA-T99 Cloud-free codebase (970), IDEA-T102 Docs describe the local app (790), IDEA-T103 Deployment docs current (780) |
| 800 | IDEA-T95 Pages render correctly and safely | Every public page renders as designed and refuses unsafe links | IDEA-T100 Public pages render correctly (890), IDEA-T101 Unsafe links refused (880) |

The whole product, including what is already built and the milestone after this one (MS-140, IdeaCms 1.1:
authoring complete, epic IDEA-T202 at 600), is in [SPEC.md](SPEC.md).

Tasks: IDEA-T97 = IDEA-T89 then IDEA-T90; IDEA-T98 = IDEA-T104; IDEA-T99 = IDEA-T88; IDEA-T100 = IDEA-T38,
IDEA-T49; IDEA-T101 = IDEA-T7; IDEA-T102 = IDEA-T20; IDEA-T103 = IDEA-T105.

## 5. Out of scope (not before this milestone)
- The four remaining authoring stories (theme contrast test, inline theme override, `/ideas` as a Data page,
  paste-to-asset media) wait for MS-140.
- Permanent exclusions (public hosting, the public demo, server moves, test backfill, open-ended sweeps, new citizen
  kinds or package formats) are on the spec's **Never in the product** list (SPEC.md §2.2).

## 6. Current verified state
- Shared run menu adopted: `run.ps1` on `Invoke-AppRun` deploys to `<Release folder>\IdeaCms\` (a042c62, MAT-T306; flat Release only since MAT-T550).
- Development config points at local SQL Server (8adcf64, IDEA-T79); nuget restore uses only vendored packages (a0cd8cd).
- MindAttic.Storage 1.0.0 replaced MindAttic.Media (f84c0ac); Vault 7.0.0 and Log 3.0.0 vendored (5e1c0ea, 48ef31d).
- Recent bug fixes landed: IDEA-T78..T87 (packer settings, forwarded headers, PageHost admin slug, seeders keep
  stored content, TabBoard z-index).
- Both builds now land and launch from the shared run menu: `run.ps1 -Redeploy` deploys
  `R:\MindAttic\Apps\IdeaCms\Debug` and `\Release`, and each answers `/_health` 200 (IDEA-T89).
- Not yet true: `C:\Apps\Ideas` still exists; `CmsDbContextFactory` and `tools/*.ps1` still default to Azure SQL;
  `infra/` still holds Azure provisioning.

## 7. Decision record
- 2026-11-27 — charter drafted from README/BIBLE/docs/tickets; Legion vote: Approve, 9/9 voters (plurality quorum
  reached, consensus 1.0), no dissent.
- Triage: 34 open (excluding the job ticket IDEA-T93) → done 1 (IDEA-T25), duplicate 0, wont-do 26 (test-coverage
  backfill, demo/Key Vault, open-ended sweeps, Hetzner move IDEA-T75..T77), kept 7 (IDEA-T7 and IDEA-T49 reworded),
  new tasks 2 (IDEA-T104, IDEA-T105).
- 2026-11-30 — MAT-T360 consolidation (MAT-T384): 9 open → done 0, superseded 0, wont-do 0, kept 9 (IDEA-T20 and
  IDEA-T102 retargeted at docs/overview.md); spec: built 75, active 9 tasks, next milestone 5 stories (MS-140).
- 2026-11-30 — MAT-T462 source-to-sea pass (MAT-T469): epics renamed to outcomes; the docs bucket IDEA-T96 dissolved into IDEA-T94.
