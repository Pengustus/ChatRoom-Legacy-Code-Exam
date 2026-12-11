# ChatRoom Legacy Code Exam

Refactored and extended ChatRoom ASP.NET Core application, based on the SoftUni
"Working with Legacy Code" exam skeleton.

- **Student:** Orlin Rizov — 12V
- **Required SDK:** .NET 10 SDK (developed and verified with `10.0.404`)
- **Target framework:** `net10.0` for all five projects
- **Database:** SQL Server (SQL Server Express LocalDB by default)
- **Tests:** NUnit 4 with an EF Core InMemory database (no SQL Server required)
- **Original skeleton:** <https://github.com/Nik-Sun/ChatRoom-Legacy-Code-Exam>

## Description of the changes

### 1. Upgrade to .NET 10 LTS

- All five projects now target `net10.0`.
- EF Core, SQL Server, InMemory, Tools, ASP.NET Core Identity and the
  Entity Framework Core developer/diagnostics packages were aligned to
  `10.0.16`.
- The obsolete `Microsoft.AspNetCore.Identity` `2.2.0` package and the
  Visual Studio `Microsoft.VisualStudio.Web.CodeGeneration.Design` scaffolding
  package were removed.
- Test packages were updated: `Microsoft.NET.Test.Sdk` `18.13.0`,
  `NUnit` `4.6.1`, `NUnit3TestAdapter` `6.4.0`, `NUnit.Analyzers` `4.15.0`,
  `coverlet.collector` `10.1.1`, `Moq` `4.20.72`.

### 2. Extracted service layer

- Business logic and database access were moved out of the controllers into
  `ChatRoom.Services`:
  - `ChatService` — room details, creation, editing and deletion.
  - `UserService` — add/remove room members and the candidate user lists.
  - `MessageService` — message creation.
  - `HomeService` — the rooms of the current user.
- Service models were organized under `ChatRoom.Services.Models`
  (`ChatRoom`, `Home`, `Message`).
- The controllers now depend on the service interfaces (`IChatService`,
  `IUserService`, `IMessageService`, `IHomeService`) only. They no longer query
  `ApplicationDbContext` directly and keep request handling, model validation,
  authorization checks and HTTP responses.
- Services are registered with dependency injection in `Program.cs`.

### 3. Asynchronous database operations

- Database operations in the service layer use `FindAsync`, `AnyAsync`,
  `ToListAsync`, `FirstOrDefaultAsync` and `SaveChangesAsync`.
- The asynchronous execution is propagated through the service contracts and
  the controller actions, which are now `async Task<IActionResult>` and
  `await` the service calls. No `Task.Run`, `Result` or `Wait()` is used.

### 4. Room membership management

- `AddUser` now has a working POST action. Only the room owner can add a user,
  the room and user must exist and duplicate memberships are rejected.
- `RemoveUser` was completed with GET and POST actions and a new
  `RemoveUser.cshtml` view. Only the room owner can remove a member, the
  membership must exist and the owner cannot remove themselves.
- After a successful change the user is redirected to the room details page so
  the updated member list is shown.
- The reusable `_UserFormPartial` is used for both Add and Remove.

### 5. Automated tests

- Every provided test method is implemented with meaningful assertions.
- Every service operation is covered, including room lookup (`GetChatRoomAsync`)
  and membership checks (`IsMemberAsync`).
- Additional tests cover duplicate additions, invalid room/user IDs, removing
  the owner, and non-owner attempts to manage another user's room.
- Tests inherit from `UnitTestsBase`, use `TestDb`, isolated InMemory databases
  and asynchronous service calls.

### 6. Seed data fix

The supplied seed created users without `Id` values, which EF Core 10 rejects
when the model is built (`no value was provided for the required property 'Id'`).
The seed users now have stable GUID IDs, so a fresh database is created and
seeded correctly.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) — verify with:

  ```text
  dotnet --list-sdks
  ```

- SQL Server Express LocalDB (installed with SQL Server Express or Visual
  Studio) or another reachable SQL Server instance.
- Visual Studio is **not** required; everything can be done with the .NET CLI.

## Local database setup

The default connection string in `ChatRoom.WebApp/appsettings.json` targets
SQL Server Express LocalDB:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ChatRoom;Trusted_Connection=True;MultipleActiveResultSets=true"
```

`ApplicationDbContext` calls `Database.EnsureCreated()` and seeds the
demonstration accounts, rooms and messages automatically on first start. To use
a different SQL Server instance, change `DefaultConnection` (for example in
`appsettings.Development.json`, which is ignored by git).

To recreate the seeded database from scratch:

```text
sqlcmd -I -S "(localdb)\MSSQLLocalDB" -Q "DROP DATABASE ChatRoom"
```

## Build and test

From the solution directory:

```text
dotnet restore ChatRoom.sln
dotnet build ChatRoom.sln
dotnet test ChatRoom.sln
```

All 14 tests should pass. The tests use EF Core InMemory and do not need a
running SQL Server.

## Run the application

```text
dotnet run --project ChatRoom.WebApp
```

If you use Visual Studio, set `ChatRoom.WebApp` as the startup project
(right-click it in Solution Explorer and choose **Set as Startup Project**).
The other four projects are class libraries or the test project and cannot be
launched directly.

Use the development URL printed by the application. The supplied launch profile
uses:

- <https://localhost:13369>
- <http://localhost:13370>

## Demonstration accounts

The username is also used as the password:

| Username | Password |
| --- | --- |
| guest | guest |
| guest2 | guest2 |
| maria | maria |

## Project structure

| Project | Purpose |
| --- | --- |
| `ChatRoom.Data` | EF Core entities, `ApplicationDbContext`, seed data |
| `ChatRoom.Services` | Service contracts, service implementations and service models |
| `ChatRoom.WebApp` | ASP.NET Core MVC controllers, Razor views and Identity UI |
| `ChatRoom.Tests.Common` | `TestDb` with an isolated EF Core InMemory database |
| `ChatRoom.Tests` | NUnit service tests |

## Submission

The solution and tests are committed to the student's GitHub repository. Build
outputs, IDE caches, local database files and personal credentials are excluded
by `.gitignore`.

## Source

Original teaching material: SoftUni / Software University, Software Engineering
course, Working with Legacy Code exam skeleton. The original ChatRoom project
is at <https://github.com/SoftUni/ChatRoom>. Existing third-party license files
are retained in `ChatRoom.WebApp/wwwroot/lib`.
