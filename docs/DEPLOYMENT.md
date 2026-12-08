# Deploying IdeaCms

IdeaCms is an internal app with **one local deployment**: a Release build published flat to
`<Release folder>\IdeaCms` (`R:\Apps\IdeaCms` on the owner's machine) by the shared MindAttic run menu
([RELEASE.md](RELEASE.md), milestone MS-9 "IdeaCms local 1.0").

It is still a single deployment ([BIBLE §1](BIBLE.md#M.IDEA-§1)): pages, themes, plugins and components go
live by uploading a `.idea`, not by redeploying. Redeploy only when the engine itself changes.

> **Azure is retired (2026-11-26, MAT-T297).** The App Service sites (the company site `mindattic` and the
> public demo `mindattic-ideas-demo`), Azure SQL, Blob Storage, Key Vault, the `azure-deploy.yml` CI deploy
> and the hourly `demo-reset.yml` were all decommissioned. Nothing in this repo publishes online any more.
> See [Retired](#retired-2026-11-26) at the end for what is left behind and where the old runbook went.

---

## Deploy with the run menu

From the repo root:

```pwsh
.\run.bat                       # or .\run.ps1: the menu
.\run.ps1 -Redeploy             # 1) Redeploy: build Release and publish it to R:\Apps\IdeaCms
.\run.ps1 -RunDebug             # 2) Run Debug: build Debug and run it from the repo's own bin
.\run.ps1 -RunRelease           # 3) Run Release: start the deployed copy, no build
.\run.ps1 -Redeploy -RunRelease # 13) Deploy & Run
.\run.ps1 -Redeploy -DryRun     # print what would be built and launched, do nothing
```

`/release` does the same as Redeploy. The menu itself lives in the shared `deploy-lib.ps1`
(`MindAttic.Agency\shared\`); `run.ps1` only carries IdeaCms' overrides:

1. **PreBuild**, once per Redeploy: packs and signs the first-party library
   (`library\tools\pack-all.ps1 -Sign -Install`), then copies the deployed `media\` folder into the new
   build so uploads survive the swap.
2. **Publish**: `dotnet publish` of `src\IdeaCms.Blazor` in Release (self-contained, single-file
   `IdeaCms.Blazor.exe`), swapped into `R:\Apps\IdeaCms` keeping the state the app wrote there. There is
   one flat Release folder; Debug is never deployed.
3. **PostBuild**: runs the deployed exe with `--write-settings-manifest`, so MindAttic.Vault.Desktop can
   edit IdeaCms' settings (LAMP).

Both runs are **Development**, on `https://localhost:7207` and `http://localhost:5229`. Development is
what applies the EF migrations at boot (`MigrateAsync`) and auto-installs every `.idea` in the packed
library: `run.ps1` sets `IDEAS_DROPBOX` to `library\dist`, so a Redeploy that repacked a package
replaces the installed one on the next start.

## What the deployment needs

| Need | Where it comes from |
|---|---|
| The .NET 10 SDK | Only to build; the Release exe is self-contained. |
| A SQL Server database | `ConnectionStrings:IdeaCms` (config, Vault settings, or `ConnectionStrings__IdeaCms`). With none set, the app uses the MindAttic Vault Databases entry (`%APPDATA%\MindAttic\Databases\providers.json`) on mindattic-01: `IdeaCmsDev` for a Development run (and `dotnet ef`, `tools/install-library.ps1`, `tools/import-frontpage.ps1`), `IdeaCms` otherwise; a missing entry fails naming it, and there is no LocalDB fallback (IDEA-T223). It must be SQL Server: `Pages` is a temporal table. |
| Auth secrets | The machine-local MindAttic.Vault `Security` bucket (`pepper.v1`, `bootstrap-token`, `reset-token-key`, `dp-kek`); see [DEV_LOGIN.md](DEV_LOGIN.md). No `pepper.v1` means no start. |
| The package-signing public cert | The Vault `PackageSigning` bucket. Without it every `.idea` install fails closed ([M.IDEA-LAW-10](BIBLE.md#M.IDEA-LAW-10)). |
| Data Protection key ring | Local disk, `%APPDATA%\MindAttic\DataProtection\IdeaCms` (override with `DataProtection:KeyRingPath`); in Production it is also DPAPI-protected on Windows. |
| Media | Local disk through MindAttic.Storage, under the content root's `media\` (`R:\Apps\IdeaCms\media` for the deployed copy). `Media:Provider=local` is the only provider ([BIBLE §4.11](BIBLE.md#M.IDEA-§4.11)). |

There is no `.env` file and no User Secrets: every credential flows through MindAttic.Vault
([HOUSE-LAW-3](../../MindAttic.HouseRules.md#HOUSE-LAW-3)). Configuration precedence, highest first:
environment variables, the Vault files, the Vault settings IdeaCms projects onto its keys, then
`appsettings*.json`.

### First sign-in

On an empty database the boot sequence migrates, seeds, and creates `admin` from the Vault
`bootstrap-token` with a forced password change. Sign in at `https://localhost:7207/login`; the steps are
in [DEV_LOGIN.md](DEV_LOGIN.md).

### How the app starts

The server listens **before** the boot sequence (migrate in Development, discovery, seed, admin
bootstrap, `.idea`/`.idealist` provisioning, the dropbox install) runs ([BIBLE §4.14](BIBLE.md#M.IDEA-§4.14)):

- **`/_health`** answers 200 at once and never touches the database. `X-IdeaCms-Ready` is `false` until
  the boot sequence finishes; `X-IdeaCms-Version` is the build (`+<commit>`).
- **Everything else** gets `503 starting` with `Retry-After: 10` until then.
- **A transient failure** (SQL, socket, timeout) is retried: 8 attempts, 5 s doubling to 60 s apart.
  Every step is idempotent.
- **A permanent failure** (a missing setting, a bad `.idealist`, retries spent) logs
  `[startup] initialisation FAILED` and exits with code **1**.

---

## The vendored NuGet packages, and why `lib/local-packages/` is in git

IdeaCms references private MindAttic packages (`MindAttic.Vault`, `MindAttic.Legion`,
`MindAttic.Authentication`, `MindAttic.Storage`, `MindAttic.Log`, `MindAttic.Export`,
`MindAttic.Ideas.Page.Frontpage`). `nuget.config` clears every machine feed and lists only the
git-tracked `lib/local-packages/` and nuget.org, so a fresh clone restores the same way on any machine.
A missing local source would otherwise fail the restore with a confusing `NU1101`/`NU1301`.
`.gitignore` excludes `*.nupkg` globally and re-includes this folder.

**When you bump a MindAttic package:** drop the new `.nupkg` in `lib/local-packages/` *and* update the
`PackageReference`. Old versions can stay; NuGet picks the one the csproj asks for.

---

## Configuration reference

`__` maps to `:` when set as an environment variable.

| Setting | Default | Notes |
|---|---|---|
| `ConnectionStrings:IdeaCms` | Vault Databases entry `IdeaCmsDev` (Development) / `IdeaCms` | Both on mindattic-01 (IDEA-T223). |
| `DataProtection:KeyRingPath` | `%APPDATA%\MindAttic\DataProtection\IdeaCms` | Production only reads it; Development always uses the default folder. |
| `Media:Provider` | `local` | Anything else fails startup closed. |
| `MindAttic:Auth:Reset:PublicBaseUrl` | `https://localhost:7207` | The base of password-reset links. |
| `IdeaCms:Idealist` / `IDEACMS_IDEALIST` | unset | A `.idealist` to provision at boot instead of the whole library ([BIBLE §4.9](BIBLE.md#M.IDEA-§4.9)). |
| `IDEAS_DROPBOX` | `library\dist` (set by `run.ps1`) | Development only: `.idea` files here install at boot with override. |
| `ASPNETCORE_ENVIRONMENT` / `--environment` | `Development` (both runs) | Production turns off `MigrateAsync` and the dropbox install, so it needs an already-migrated database, and it persists the Data Protection ring under DPAPI. |

---

## Getting content in

- **A page or widget**: upload the `.idea` through Admin. No redeploy ([BIBLE §1](BIBLE.md#M.IDEA-§1)).
- **An image**: Admin, Media.
- **A video, or anything large**: `--upload-media` streams from disk into the media store instead of
  crossing a SignalR circuit:
  ```pwsh
  dotnet run --project src/IdeaCms.Blazor -- --upload-media .\feature.mp4 --folder site
  ```
  `/_media/{uid}` then serves it from disk with Range support ([BIBLE §4.11](BIBLE.md#M.IDEA-§4.11)).
  Run it against the deployed copy's database and media folder (same `ConnectionStrings__IdeaCms`, run
  from `R:\Apps\IdeaCms`) to land it there.
- **A whole authored site**: export it where you built it, import it where it should live
  ([BIBLE §4.9](BIBLE.md#M.IDEA-§4.9)). This is the only path that carries hand-curation: composed page
  bodies, extracted media and the `ComponentMetadata` rows behind `frommd`/`fromhtml` slots, plus which
  `.idea` packages a fresh deployment should install.
  ```pwsh
  dotnet run --project src/IdeaCms.Blazor -- --export-idealist D:\temp\site.idealist

  # against the target database: dry run first; it prints exactly what it would create and update
  $env:ConnectionStrings__IdeaCms = '<target connection string>'
  dotnet run --project src/IdeaCms.Blazor -- --import-idealist D:\temp\site.idealist --dry-run
  dotnet run --project src/IdeaCms.Blazor -- --import-idealist D:\temp\site.idealist
  ```
  Safe to re-run: pages reconcile on uid then slug (so the baseline seed's pages are **adopted**, not
  duplicated) and media is matched by SHA-256 (so nothing re-uploads). The import reports how many pages
  carry `Author` trust (raw, unsanitized markup), and `--untrusted` refuses it.

---

## Troubleshooting

**The app exits at start with `Required auth secret '<name>' was not found`.** The Vault `Security`
bucket is missing that key; see [DEV_LOGIN.md](DEV_LOGIN.md).

**`[startup] initialisation FAILED` after a SQL error.** The connection string points at a server that
is not reachable: mindattic-01 down or off the tailnet, or a Vault Databases entry naming the wrong database or login. Development
retries transient SQL failures for about four minutes before giving up.

**`/_health` is 200 but every page 404s.** The catalog seeded but no pages exist: expected on a
brand-new database until content is installed or an `.idealist` is imported.

**Every `.idea` install fails with "No trusted package-signing certificate".** The Vault
`PackageSigning` public cert is missing. Always pack with `pack-all.ps1 -Sign` (the Redeploy does): an
unsigned package is refused on every path.

**Uploads vanished after a Redeploy.** Media lives in `R:\Apps\IdeaCms\media`; PreBuild copies it into
each new build and the deploy keeps it. If it was run from somewhere else, the uploads are in that
content root's `media\` instead.

**Signed-in sessions all ended after moving the app.** The Data Protection key ring is per machine
(`%APPDATA%`, DPAPI). A new machine or user profile starts a new ring; sign in again.

---

## Retired (2026-11-26)

Azure hosting was decommissioned with MAT-T297. What that removed, and what is left:

| Was | Now |
|---|---|
| App Service: the company site `mindattic` and the public demo `mindattic-ideas-demo` | Gone. No public demo; run locally and sign in at `/login`. |
| Azure SQL (`MindAtticIdeas`, the demo template and demo database), Entra-only access | Gone. A SQL Server database, moving to mindattic-01 (M.ORCH-T3203). |
| Blob Storage for media and the Data Protection key ring | Gone. Media and the key ring are on local disk; `MindAttic.Storage.Azure` was removed (IDEA-T213). |
| Key Vault for auth secrets, `dp-protect`, `signing-cert-public`, Turnstile | Gone. The machine-local MindAttic.Vault buckets. |
| CI deploy `.github/workflows/azure-deploy.yml` and hourly `demo-reset.yml` | Not used. The files are still in the repo, awaiting the owner's removal. |
| `infra/main.bicep`, `infra/webapp.bicep`, `infra/provision.ps1`, `infra/migrate.ps1` | The scripts were removed (IDEA-T88); the Bicep files remain, unused. |
| The demo login reveal (`IDemoAccess`, `POST /_demo/reveal`, Turnstile) | Still in the code, inert: it does nothing unless `Demo:Url` and `Demo:KeyVaultUri` are configured. |

The full Azure runbook (provisioning, GitHub OIDC credentials, the demo reset, App Service
troubleshooting) is in git history: `git log -- docs/DEPLOYMENT.md`, then `git show <commit>:docs/DEPLOYMENT.md`
for the commit before IDEA-T105.
