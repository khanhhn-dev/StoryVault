# TruyenApp

Multi-user web app for managing comic/manga collections.

## Stack
- ASP.NET Core MVC (controllers + `.cshtml` views). No Razor Pages, Blazor or React.
- EF Core + Npgsql, PostgreSQL on Supabase (session pooler).
- ASP.NET Core Identity with a hand-written `AccountController`.

## Current state
Project and `AppDbContext` exist. Models and feature flows are still missing.

## Structure
`Controllers/`, `Services/`, `Data/`, `Models/`, `ViewModels/`, `Views/`

## Models
- `ApplicationUser : IdentityUser<Guid>`; roles are `IdentityRole<Guid>`
- `AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>`
- `Series`: Id, Title, Author, Publisher, CreatedByUserId, Volumes
- `Volume`: Id, SeriesId, Number, CoverUrl?, ListPrice (decimal), CreatedByUserId
- `UserVolume`: Id, UserId, VolumeId, Status (`Owned` | `Wishlist`), PaidPrice?, PurchasedAt? (DateOnly)
- Unique: `(UserId, VolumeId)`, `(SeriesId, Number)`

## IDs
- All IDs are `Guid`, generated in code with the installed `Medo.Uuid7` package: `Medo.Uuid7.NewUuid7().ToGuid()`.
- This includes users and roles. Never use `Guid.NewGuid()` or int identity keys for our entities.

## User reference
- `CreatedByUserId` follows the same rule: plain `Guid`, no foreign key, no navigation.
- `UserVolume.UserId` is a plain `Guid` column: no foreign key, no navigation property to or from `ApplicationUser`.
- Index it through the unique `(UserId, VolumeId)`. If a user is deleted, the service removes their `UserVolume` rows.
- `Series` -> `Volume` -> `UserVolume` keep normal foreign keys.

## Flows
1. Register, login, logout.
2. Browse and search series and their volumes (anonymous).
3. Non-admin signed-in users add a volume to library or wishlist, change status, remove.
4. Only the `Admin` role can create, edit and delete series and volumes (`[Authorize(Roles = "Admin")]` on GET and POST). Keep saving `CreatedByUserId`; do not check ownership.
5. `Admin` cannot delete a series or volume that any user has in their library or wishlist; show a Vietnamese error message.
6. Series titles are unique, case-insensitive and trimmed.
7. Seed the `Admin` and `User` roles through EF Core `HasData`; do not seed an admin account or passwords.

## Rules
- Thin controllers, logic in services. No repository layer.
- Views receive view models, not entities.
- Take `UserId` from the signed-in user, never from the form or URL.
- Every POST uses `[ValidateAntiForgeryToken]`.
- Never put connection strings or passwords in code; use user secrets.

## Workflow
- One flow at a time; state a short plan before editing.
- Run `dotnet build` after changes.
- Ask before running `dotnet ef database update` or removing migrations.