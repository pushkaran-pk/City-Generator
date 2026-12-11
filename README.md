# City Generator

Builds roads and buildings from real [OpenStreetMap](https://www.openstreetmap.org) data, using C#.

The repository has two independent parts:

| Folder | What it is |
|---|---|
| `CityGenerator/` | A Unity game that generates a 3D city from a randomly chosen map |
| `dotnet/` | A .NET 10 library and ASP.NET Core API that parse OpenStreetMap files and report statistics |

## .NET library and API

### Run it

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
cd dotnet
dotnet run --project src/CityGenerator.Api --urls http://localhost:5000
```

In another terminal, from the repository root, upload one of the bundled maps:

```bash
curl -F "file=@CityGenerator/Assets/Resources/Paris.txt" http://localhost:5000/api/maps/statistics
```

The response contains `nodeCount`, `roadCount`, `buildingCount`, `roadLengthKilometres`, `averageBuildingHeightMetres` and `tallestBuildingMetres`.

### Test it

```bash
cd dotnet
dotnet test
```

### C# and .NET concepts

| Concept | Where |
|---|---|
| Records and inheritance from an abstract record | `OsmElement.cs`, `OsmWay.cs` |
| Interface and dependency injection | `IOsmParser.cs`, `Program.cs` |
| `async`/`await` with cancellation | `OsmParser.cs`, `Program.cs` |
| LINQ | `OsmParser.cs`, `MapStatistics.cs` |
| Generic method with an `IParsable<T>` constraint | `OsmParser.cs` |
| Custom exception, returned by the API as HTTP 400 | `OsmFormatException.cs`, `Program.cs` |
| Extension method | `MapStatistics.cs` |
| Iterator with `yield return` | `OsmMap.cs` |
| Enum, pattern matching and ranges | `OsmWay.cs` |
| xUnit tests, including API tests | `dotnet/tests/` |

## Unity game

- Generates road and building meshes from OpenStreetMap data
- Picks one of the bundled maps at random
- Fuel pickups spawn on nearby roads, and the score rises while fuel lasts
- Saves the high score

C# used here includes an abstract base class (`InfrastructureBehaviour`), a generic attribute reader, an implicit conversion operator and coroutines. The scripts are in `CityGenerator/Assets/Scripts`.

## Data and license

Map data © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright), available under the Open Database License.

The code is covered by the [LICENSE](LICENSE) file. Third-party Unity assets keep their own terms.
