# Gianjey.WebAPiNetCore5

**English** | [Italiano](README.it.md)

A sample Web API in ASP.NET Core on .NET 10 that manages an archive of movies on SQL Server: list, read, insert, update and delete.

Data access goes through a repository (`IMovieRepository`), so the controller does not depend on Entity Framework.

![Swagger page with the five operations](docs/img/swagger.png)

## How it works

![The layers a request goes through](docs/img/schema.png)

- `MoviesController` receives the requests on `/api/Movies` and decides the response code.
- `MovieRepository` reads and writes the movies; the controller receives it as `IMovieRepository`.
- `MoviesDbContext` is the Entity Framework Core 10 context and maps the `Movie` class to the `Movie` table.
- `Program.cs` registers repository, context and Swagger and starts the application.

The project references two NuGet packages: `Microsoft.EntityFrameworkCore.SqlServer` 10.0.16 and `Swashbuckle.AspNetCore` 11.0.1.

## The operations

| Method | Address | What it does | Response |
| --- | --- | --- | --- |
| GET | `/api/Movies` | List of movies | 200 with the list |
| GET | `/api/Movies/{id}` | One movie | 200 with the movie; 404 if it does not exist |
| POST | `/api/Movies` | Inserts a movie | 201 with the movie and the `Location` header; 400 if the data is not valid |
| PUT | `/api/Movies/{id}` | Updates a movie | 204; 400 if the data is not valid or if the `id` in the address differs from the one of the movie; 404 if it does not exist |
| DELETE | `/api/Movies/{id}` | Deletes a movie | 204; 404 if it does not exist |

A movie has this form:

```json
{
  "id": 1,
  "name": "Blade Runner",
  "genre": "Fantascienza",
  "duration": "117 min",
  "releaseDate": "1982-06-25T00:00:00"
}
```

In the insert `id` is omitted: the database assigns it.

`name`, `genre` and `duration` are required and at most 255 characters long. `releaseDate` must be between 1900-01-01 and 2079-06-06, the limits of the `SMALLDATETIME` column. When a value is not valid, the 400 response lists the wrong fields.

## Getting started

You need the .NET 10 SDK and SQL Server, LocalDB or Express included.

### 1. Database

Create a `MoviesDb` database and the table with the script `DbProject/dbo/Tables/Movie.sql`:

```
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "CREATE DATABASE MoviesDb"
sqlcmd -S "(localdb)\MSSQLLocalDB" -d MoviesDb -i DbProject\dbo\Tables\Movie.sql
```

Alternatively, publish the `DbProject` database project from Visual Studio.

The `Movie` table has five columns: `Id` (`INT IDENTITY`, primary key), `Name`, `Genre` and `Duration` (`NVARCHAR(255)`) and `ReleaseDate` (`SMALLDATETIME`), all `NOT NULL`.

### 2. Connection string

In `MovieApi/appsettings.json` the `MoviesDbConnectionString` string points to LocalDB:

```json
"MoviesDbConnectionString": "Server=(localdb)\\MSSQLLocalDB;Database=MoviesDb;Trusted_Connection=True;MultipleActiveResultSets=true"
```

For another server, change `Server=`.

### 3. Run

```
cd MovieApi
dotnet run
```

The API answers on `https://localhost:5001` and `http://localhost:5000`. The Swagger page, active only in the `Development` environment, is at `/swagger`.

The project and the repository keep the original name `WebApiNetCore5`, from when they were written for .NET 5.

## Structure

| Path | Content |
| --- | --- |
| `MovieApi/Controllers/MoviesController.cs` | The five operations |
| `MovieApi/Models/Movie.cs` | The movie, with its validation rules |
| `MovieApi/Models/MoviesDbContext.cs` | Entity Framework context |
| `MovieApi/Repositories/` | `IMovieRepository` and `MovieRepository` |
| `MovieApi/Program.cs` | Services, Swagger and startup |
| `MovieApi/appsettings.json`, `MovieApi/Properties/launchSettings.json` | Connection string; addresses and environment used at startup |
| `MovieApi/WebApiNetCore5.csproj`, `MovieApi/WebApiNetCore5.sln` | Project for `net10.0` and Visual Studio solution, which also includes `DbProject` |
| `DbProject/` | SQL Server database project (`DbProject.sqlproj`) with the `Movie` table |
| `VersionWithoutRepository.7z` | Previous version, without the repository |
| `docs/img/` | The two images of this page |

## Tests

On 26 December 2026 the project was compiled with the .NET 10 SDK and run on SQL Server 2019 LocalDB with the table created by `Movie.sql`. All the responses in the table were verified, including those for movies that do not exist and for invalid data (missing field, 256-character name, date missing, out of range or badly written), together with the Swagger page.

On 29 December 2026 `MovieApi/WebApiNetCore5.sln` was built with the MSBuild of Visual Studio 2026 (.NET SDK 11.0.101, target `net10.0`), on a copy of the repository: 0 errors, 0 warnings, for both the API and `DbProject`, which produces `DbProject.dacpac`. `dotnet build` on the solution compiles the API but stops on `DbProject`, which needs the SQL Server Data Tools of Visual Studio; `dotnet build WebApiNetCore5.csproj` works. On that day the API was not run and the database project was not published to a server.

Not tested: publishing `DbProject` to a server, the content of `VersionWithoutRepository.7z`, the HTTPS address.
