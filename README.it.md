# Gianjey.WebAPiNetCore5

[English](README.md) | **Italiano**

Esempio di Web API in ASP.NET Core su .NET 10 che gestisce un archivio di film su SQL Server: elenco, lettura, inserimento, modifica e cancellazione.

L'accesso ai dati passa per un repository (`IMovieRepository`), così il controller non dipende da Entity Framework.

![Pagina Swagger con le cinque operazioni](docs/img/swagger.png)

## Come funziona

![I livelli attraversati da una richiesta](docs/img/schema.png)

- `MoviesController` riceve le richieste su `/api/Movies` e decide il codice di risposta.
- `MovieRepository` legge e scrive i film; il controller lo riceve come `IMovieRepository`.
- `MoviesDbContext` è il contesto di Entity Framework Core 10 e associa la classe `Movie` alla tabella `Movie`.
- `Program.cs` registra repository, contesto e Swagger e avvia l'applicazione.

Il progetto usa due pacchetti NuGet: `Microsoft.EntityFrameworkCore.SqlServer` 10.0.16 e `Swashbuckle.AspNetCore` 11.0.1.

## Le operazioni

| Metodo | Indirizzo | Cosa fa | Risposta |
| --- | --- | --- | --- |
| GET | `/api/Movies` | Elenco dei film | 200 con l'elenco |
| GET | `/api/Movies/{id}` | Un film | 200 con il film; 404 se non esiste |
| POST | `/api/Movies` | Inserisce un film | 201 con il film e l'intestazione `Location`; 400 se i dati non sono validi |
| PUT | `/api/Movies/{id}` | Modifica un film | 204; 400 se i dati non sono validi o se l'`id` dell'indirizzo è diverso da quello del film; 404 se non esiste |
| DELETE | `/api/Movies/{id}` | Cancella un film | 204; 404 se non esiste |

Un film ha questa forma:

```json
{
  "id": 1,
  "name": "Blade Runner",
  "genre": "Fantascienza",
  "duration": "117 min",
  "releaseDate": "1982-06-25T00:00:00"
}
```

Nell'inserimento `id` si omette: lo assegna il database.

`name`, `genre` e `duration` sono obbligatori e lunghi al massimo 255 caratteri. `releaseDate` deve essere compresa tra il 1900-01-01 e il 2079-06-06, i limiti della colonna `SMALLDATETIME`. Quando un dato non è valido la risposta 400 elenca i campi sbagliati.

## Avvio

Servono l'SDK .NET 10 e SQL Server, anche LocalDB o Express.

### 1. Database

Creare un database `MoviesDb` e la tabella con lo script `DbProject/dbo/Tables/Movie.sql`:

```
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "CREATE DATABASE MoviesDb"
sqlcmd -S "(localdb)\MSSQLLocalDB" -d MoviesDb -i DbProject\dbo\Tables\Movie.sql
```

In alternativa si può pubblicare il progetto di database `DbProject` da Visual Studio.

La tabella `Movie` ha cinque colonne: `Id` (`INT IDENTITY`, chiave primaria), `Name`, `Genre` e `Duration` (`NVARCHAR(255)`) e `ReleaseDate` (`SMALLDATETIME`), tutte `NOT NULL`.

### 2. Stringa di connessione

In `MovieApi/appsettings.json` la stringa `MoviesDbConnectionString` punta a LocalDB:

```json
"MoviesDbConnectionString": "Server=(localdb)\\MSSQLLocalDB;Database=MoviesDb;Trusted_Connection=True;MultipleActiveResultSets=true"
```

Per un altro server basta cambiare `Server=`.

### 3. Esecuzione

```
cd MovieApi
dotnet run
```

L'API risponde su `https://localhost:5001` e `http://localhost:5000`. La pagina Swagger, attiva solo nell'ambiente `Development`, è su `/swagger`.

Il progetto e il repository conservano il nome originale `WebApiNetCore5`, di quando erano scritti per .NET 5.

## Struttura

| Percorso | Contenuto |
| --- | --- |
| `MovieApi/Controllers/MoviesController.cs` | Le cinque operazioni |
| `MovieApi/Models/Movie.cs` | Il film, con le sue regole di validazione |
| `MovieApi/Models/MoviesDbContext.cs` | Contesto di Entity Framework |
| `MovieApi/Repositories/` | `IMovieRepository` e `MovieRepository` |
| `MovieApi/Program.cs` | Servizi, Swagger e avvio |
| `MovieApi/appsettings.json`, `MovieApi/Properties/launchSettings.json` | Stringa di connessione; indirizzi e ambiente usati all'avvio |
| `MovieApi/WebApiNetCore5.csproj`, `MovieApi/WebApiNetCore5.sln` | Progetto per `net10.0` e soluzione di Visual Studio, che comprende anche `DbProject` |
| `DbProject/` | Progetto di database SQL Server (`DbProject.sqlproj`) con la tabella `Movie` |
| `VersionWithoutRepository.7z` | Versione precedente, senza il repository |
| `docs/img/` | Le due immagini di questa pagina |

## Prove

Il 26 dicembre 2026 il progetto è stato compilato con l'SDK .NET 10 ed eseguito su SQL Server 2019 LocalDB con la tabella creata da `Movie.sql`. Tutte le risposte della tabella sono state verificate, comprese quelle per film inesistenti e dati non validi (campo mancante, nome di 256 caratteri, data mancante, fuori intervallo o scritta male), insieme alla pagina Swagger.

Il 29 dicembre 2026 `MovieApi/WebApiNetCore5.sln` è stata compilata con MSBuild di Visual Studio 2026 (SDK .NET 11.0.101, destinazione `net10.0`), su una copia del repository: 0 errori, 0 avvisi, sia per l'API sia per `DbProject`, che produce `DbProject.dacpac`. `dotnet build` sulla soluzione compila l'API ma si ferma su `DbProject`, che richiede SQL Server Data Tools di Visual Studio; `dotnet build WebApiNetCore5.csproj` funziona. Quel giorno l'API non è stata eseguita e il progetto di database non è stato pubblicato su un server.

Non provati: la pubblicazione di `DbProject` su un server, il contenuto di `VersionWithoutRepository.7z`, l'indirizzo HTTPS.
