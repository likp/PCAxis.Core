# Repository guide

## Build and test

The SDK version is pinned in `global.json`. The library targets `netstandard2.0`; its MSTest project targets `net8.0`.

```sh
dotnet restore PCAxis.Core.sln
dotnet build PCAxis.Core.sln --no-restore --configuration Debug
dotnet build PCAxis.Core.sln --no-restore --configuration Release
```

Run the test application and a single test with:

```sh
dotnet run --project PCAxis.Core.Tests/PCAxis.Core.Tests.csproj
dotnet run --project PCAxis.Core.Tests/PCAxis.Core.Tests.csproj -- --filter "FullyQualifiedName~PXFileParserTests.GetEncoding_ShouldReadAliasFile"
```

The GitHub Actions build workflow uses `dotnet test --verbosity normal`. The test project enables Microsoft.Testing.Platform; with the pinned .NET 10 SDK, `dotnet test` currently reports that its VSTest target is unsupported because `global.json` does not opt into the MTP test runner. Use `dotnet run` for local test runs unless that configuration is updated.

## Architecture

- `PCAxis.Core` is the Visual Basic library. `PCAxis.Core.Tests` is the C# MSTest project and the only test project included in `PCAxis.Core.sln`.
- `PCAxis.Paxiom.PXModel` is the central statistical-table model. It combines metadata (`PXMeta`) and data (`PXData`); `PXData` delegates matrix access to an `IDataStorage` implementation, choosing memory or file-backed storage.
- Parsing is separated from model construction: parsers implement `IPXModelParser` and report metadata/data through handlers; builders consume a parser (created through a factory) to populate a model. `PXFileParser` and `PXFileBuilder` are the PX-file implementations.
- Serialization is a separate boundary: format-specific serializers implement `IPXModelStreamSerializer` and support writing to a stream or path.
- Model transformations live in `Operations`. An operation implements `IPXOperation`; operation-specific request/parameter objects commonly live in matching `*Description` classes.
- Localization catalogues and the XSD for language resources are under `PCAxis.Core/Languages` and `PCAxis.Core/XSDSchemas`; the schema is embedded by the library project.

## Repository-specific conventions

- The library project has an empty `RootNamespace`; keep explicit VB `Namespace` declarations aligned with the existing namespaces rather than relying on a project-level namespace prefix.
- Add parser, builder, storage, serializer, and operation contracts in `PCAxis.Core/Interfaces` when a new implementation boundary is needed, and implement them with VB's `Implements` clauses.
- Keep each operation's request/description type alongside its operation in `PCAxis.Core/Operations`; check existing operation/description pairs before introducing a new pattern.
- Tests use MSTest `[TestClass]` / `[TestMethod]` attributes. Test fixture files are copied to the output directory; resolve them from `AppContext.BaseDirectory` rather than assuming the process working directory.
- `MSTestSettings.cs` enables method-level parallelization, so avoid sharing mutable test state across methods.
