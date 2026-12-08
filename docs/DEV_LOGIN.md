# Dev login on localhost — IdeaCms Admin

IdeaCms runs only on localhost now (Azure was retired on 2026-11-26, MAT-T297), and both the repo's Debug
run and the deployed Release copy at `R:\Apps\IdeaCms` run as Development, so this is how anyone signs in.
A developer signs in to Admin exactly the way any deployment seeds its first admin: through the
MindAttic.Authentication **bootstrap token**, read from the uncommitted, machine-local Vault `Security`
bucket (`%APPDATA%\MindAttic\Security\providers.json`). There is no `.env` file, no dev auto-login, and
no hardcoded admin password. `Program.cs` already lists `"Security"` among the Vault buckets it loads.

## Steps

1. **Provision the dev Security bucket** (one-time per dev machine). Create
   `%APPDATA%\MindAttic\Security\providers.json`:
   ```jsonc
   {
     "pepper.v1":       "<base64 of 32 random bytes>",
     "bootstrap-token": "<a strong >=12-char string>",
     "reset-token-key": "<base64 of 32 random bytes>",
     "dp-kek":          "<base64 of 32 random bytes>"
   }
   ```
   Generate a 32-byte base64 value:
   ```powershell
   [Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
   ```
   The file lives under `%APPDATA%`, outside the repo, so it cannot be committed.
2. **Run the app** (`run.bat` → 2) Run Debug or 3) Run Release, or `dotnet run --project src/IdeaCms.Blazor`;
   see [DEPLOYMENT.md](DEPLOYMENT.md)). On an empty database, startup
   migrates the auth schema, then the bootstrapper creates `admin` with a forced password change and
   `PasswordHash = Argon2id(bootstrap-token + pepper)`. Admin MFA is currently not required
   (`MindAttic:Auth:Mfa:RequireForAdmin = false`).
3. **Sign in** at `https://localhost:7207/login` as `admin` / `<bootstrap-token>`.
4. You are redirected to `/account/change-password`. Set a real password (>=12 chars, HIBP-checked).
   After this the bootstrap token no longer signs anyone in. Seeding is a no-op once any user exists.

## Why this path

| Concern | bootstrap token |
|---|---|
| Second secret store | **No** — the same Vault `Security` bucket production uses |
| Fail-closed | **Yes** — no `bootstrap-token` ⇒ no seed; no `pepper.v1` ⇒ no start |
| Commit risk | **None** — the secret lives in `%APPDATA%`, outside the repo |
| Forced password change | **Honored** before first use |
| Dev/prod divergence | **None** — one seed path and one secret backend (the Vault files); Key Vault went with Azure |

An uncommitted `.env` would add a second secret store, needs new parsing code, can be staged by
`git add -A`, and bypasses the forced change. A dev auto-login middleware bypasses the cookie pipeline
entirely. Neither is used.

## Reset for a clean first login

Empty the database the app is configured with (`ConnectionStrings:IdeaCms`; with none set, the Vault Databases
entry `IdeaCmsDev` on mindattic-01; ask the owner before emptying anything there): drop its tables, or
delete and recreate the database, so the next boot re-runs migrate → seed. The Azure SQL development
database is gone with the rest of Azure. Optionally
rotate the dev `bootstrap-token` in `providers.json` between runs.
