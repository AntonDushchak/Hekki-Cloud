# HekkiCloud

API that stores the data of karting clubs and decides who can see it.

| Project | Purpose |
|---|---|
| `HekkiCloud.Domain` | Entities and rules |
| `HekkiCloud.Application` | Actions |
| `HekkiCloud.Infrastructure` | PostgreSQL and external services |
| `HekkiCloud.Contracts` | Requests and responses of the API |
| `HekkiCloud.Api` | Endpoints, keys and sign-in |
| `HekkiCloud.Admin` | Platform admin application (WPF) |

`Domain`, `Application`, `Infrastructure` and `Api` have the same folders, one per module (`Access`, `Clubs`, ...).
`Admin` references only `Contracts` and works through the API.

## Start

Requires .NET 10 SDK, `dotnet-ef` and PostgreSQL.

1. Create the roles and the database in `psql` as `postgres`. `hekki_cloud_owner` runs migrations and owns the tables, `hekki_cloud` is used by the API. They are separate because row-level security does not apply to the table owner by default, and never to a superuser.

   ```sql
   CREATE ROLE hekki_cloud_owner LOGIN NOSUPERUSER NOBYPASSRLS;
   \password hekki_cloud_owner
   CREATE ROLE hekki_cloud LOGIN NOSUPERUSER NOBYPASSRLS;
   \password hekki_cloud
   CREATE DATABASE hekki_cloud OWNER hekki_cloud_owner;
   \c hekki_cloud
   GRANT USAGE ON SCHEMA public TO hekki_cloud;
   REVOKE CREATE ON SCHEMA public FROM PUBLIC, hekki_cloud;
   ALTER DEFAULT PRIVILEGES FOR ROLE hekki_cloud_owner IN SCHEMA public
     GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO hekki_cloud;
   ALTER DEFAULT PRIVILEGES FOR ROLE hekki_cloud_owner IN SCHEMA public
     GRANT USAGE, SELECT ON SEQUENCES TO hekki_cloud;
   ```

2. Save both connection strings outside the repository: in Visual Studio, right-click `HekkiCloud.Api` → **Manage User Secrets**.

   ```json
   {
     "ConnectionStrings:HekkiCloud": "Host=localhost;Port=5432;Database=hekki_cloud;Username=hekki_cloud;Password=<password>",
     "ConnectionStrings:HekkiCloudOwner": "Host=localhost;Port=5432;Database=hekki_cloud;Username=hekki_cloud_owner;Password=<password>"
   }
   ```

   Only `dotnet ef` uses `HekkiCloudOwner`. On a server, do not give it to the running API.

3. Apply the migrations. They run as `hekki_cloud_owner`, see `HekkiCloud.Api/MigrationsDbContextFactory.cs`.

   ```powershell
   dotnet ef database update --project HekkiCloud.Infrastructure --startup-project HekkiCloud.Api
   ```

   The first run logs a failed `SELECT` from `__EFMigrationsHistory`: the table does not exist yet. The run succeeded if it ends with `Done.`

   The default privileges also give the API access to `__EFMigrationsHistory`. Remove it once, in `psql` as `hekki_cloud_owner`:

   ```sql
   REVOKE ALL ON "__EFMigrationsHistory" FROM hekki_cloud;
   ```

   Some migrations change privileges by role name: the API may only add to and read `audit_log`. Keep the role names exactly `hekki_cloud` and `hekki_cloud_owner`.

   To add a migration:

   ```powershell
   dotnet ef migrations add <Name> --project HekkiCloud.Infrastructure --startup-project HekkiCloud.Api
   ```

   Read its SQL before applying it: `dotnet ef migrations script`. Never change a migration that was already applied on a server, add a new one.

4. Run:

   ```powershell
   dotnet run --project HekkiCloud.Api
   ```

`/health/live` — the API is running, `/health/ready` — the database is reachable, `/openapi/v1.json` — API description (Development only).

## API keys

Programs and club sites call the API with a key of their club, one key per installation:

```
GET /v1/club
Authorization: Bearer hk_...
```

The key is shown once, when it is issued. The database keeps only its first characters (`prefix`, to recognise it) and its SHA-256 hash. A lost key cannot be shown again: revoke it and issue a new one. Without a key, with an unknown or revoked key, or with a key of an inactive club the API answers `401`.

| Endpoint | Returns |
|---|---|
| `GET /v1/club` | the club of the key |

## Row-level security

Tables with club data are protected in the database. Each connection says who is asking:

| Setting | Meaning |
|---|---|
| `app.club_id` | the club; its rows are visible and writable |
| `app.platform` = `on` | the platform admin; all rows |

With neither set, `hekki_cloud` sees no rows. `hekki_cloud_owner` owns the tables, so the policies do not apply to it.

| Tables | Club | Platform |
|---|---|---|
| `tracks`, `club_staff`, `audit_log`, `api_keys` | reads and writes its own rows | all |
| `clubs`, `groups`, `group_clubs` | reads itself, its groups and memberships | all |
| `accounts` and other Identity tables | no policies yet | all |

A request with a key does not know its club yet, and row-level security hides all keys until it does. `find_api_key(hash)` runs as the table owner (`SECURITY DEFINER`) and returns only the club, the scopes and the id of an active key with that hash. Only `hekki_cloud` may call it.

To try it in `psql` as `hekki_cloud`:

```sql
SELECT set_config('app.club_id', '<club id>', false);
SELECT * FROM tracks;
```

## Tests

```powershell
dotnet test HekkiCloud.slnx
```

Database tests run against a separate database, `hekki_cloud_test`. **They wipe it before running**, so never point them at a database you work with. Without it they are skipped.

1. Create the database in `psql` as `postgres`. The roles already exist; privileges are per database, so they are granted again:

   ```sql
   CREATE DATABASE hekki_cloud_test OWNER hekki_cloud_owner;
   \c hekki_cloud_test
   GRANT USAGE ON SCHEMA public TO hekki_cloud;
   REVOKE CREATE ON SCHEMA public FROM PUBLIC, hekki_cloud;
   ALTER DEFAULT PRIVILEGES FOR ROLE hekki_cloud_owner IN SCHEMA public
     GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO hekki_cloud;
   ALTER DEFAULT PRIVILEGES FOR ROLE hekki_cloud_owner IN SCHEMA public
     GRANT USAGE, SELECT ON SEQUENCES TO hekki_cloud;
   ```

2. Add two connection strings to the user secrets of `HekkiCloud.Api` (or set them as environment variables):

   ```json
   "HEKKI_CLOUD_TEST_DB": "Host=localhost;Port=5432;Database=hekki_cloud_test;Username=hekki_cloud;Password=<password>",
   "HEKKI_CLOUD_TEST_DB_OWNER": "Host=localhost;Port=5432;Database=hekki_cloud_test;Username=hekki_cloud_owner;Password=<password>"
   ```

The tests apply the migrations themselves. `ClubIsolationTests` checks row-level security: two clubs do not see or change each other's rows, and a reused connection does not keep the previous club.
