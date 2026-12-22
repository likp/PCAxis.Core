# Repository guide

## Build and test

The SDK version is pinned in `global.json`. The library targets `netstandard2.0`; its MSTest project targets `net10.0`.

```sh
dotnet restore PCAxis.Core.sln
dotnet build PCAxis.Core.sln --no-restore --configuration Debug
dotnet build PCAxis.Core.sln --no-restore --configuration Release
```

Run the test suite and a single test with:

```sh
dotnet test --solution PCAxis.Core.sln
dotnet test --project PCAxis.Core.Tests/PCAxis.Core.Tests.csproj --filter "FullyQualifiedName~PXFileParserTests.GetEncoding_ShouldReadAliasFile"
```

`global.json` selects the Microsoft.Testing.Platform runner for `dotnet test`; specify projects with `--project` and solutions with `--solution`. CI runs the tests in both Debug and Release configurations.

## Architecture

- The active `PCAxis.Core` library is implemented in C# at `PCAxis.Core.CSharp/PCAxis.Core.csproj`. It targets `netstandard2.0`, retains the `PCAxis.Core` assembly/package identity, and is the implementation built and tested by `PCAxis.Core.sln`.
- The original Visual Basic project at `PCAxis.Core/PCAxis.Core.vbproj` is retained as a compatibility reference. It is intentionally excluded from the solution and package workflow; build it directly only when validating against the frozen baseline.
- `PCAxis.Core.Tests` is the C# MSTest project. It references the C# implementation by default; set `PCAxisCoreLanguage=VisualBasic` to run the same characterization tests against the VB baseline.
- The C# port uses `PCAxis.Core.MetadataRewriter` after build to restore CLR metadata that C# cannot express directly, including named parameterized properties. `PCAxis.Paxiom.Value.ValueString` is the one approved API deviation from the VB baseline; the C# type remains `PCAxis.Paxiom.Value`.
- `PCAxis.Paxiom.PXModel` is the central statistical-table model. It combines metadata (`PXMeta`) and data (`PXData`); `PXData` delegates matrix access to an `IDataStorage` implementation, choosing memory or file-backed storage.
- Parsing is separated from model construction: parsers implement `IPXModelParser` and report metadata/data through handlers; builders consume a parser (created through a factory) to populate a model. `PXFileParser` and `PXFileBuilder` are the PX-file implementations.
- Serialization is a separate boundary: format-specific serializers implement `IPXModelStreamSerializer` and support writing to a stream or path.
- Model transformations live in `Operations`. An operation implements `IPXOperation`; operation-specific request/parameter objects commonly live in matching `*Description` classes.
- Localization catalogues and the XSD for language resources are under `PCAxis.Core/Languages` and `PCAxis.Core/XSDSchemas`; the schema is embedded by the library project.

## Repository-specific conventions

- The library project has an empty `RootNamespace`; preserve explicit namespaces and do not rely on a project-level namespace prefix.
- Add parser, builder, storage, serializer, and operation contracts in the library's `Interfaces` directory when a new implementation boundary is needed.
- Keep each operation's request/description type alongside its operation in `PCAxis.Core/Operations`; check existing operation/description pairs before introducing a new pattern.
- Tests use MSTest `[TestClass]` / `[TestMethod]` attributes. Test fixture files are copied to the output directory; resolve them from `AppContext.BaseDirectory` rather than assuming the process working directory.
- `MSTestSettings.cs` enables method-level parallelization, so avoid sharing mutable test state across methods.
