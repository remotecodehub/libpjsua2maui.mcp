# Architecture

## Goal

Provide agents with reliable, version-aware knowledge about `libpjsua2maui`: its public C# API, generated SWIG layer, native pjproject relationship, platform availability, lifecycle constraints, and useful development examples.

## Solution boundaries

```text
libpjsua2maui.mcp.slnx
  ├─ src/libpjsua2maui.mcp          Shared MCP/domain implementation
  ├─ src/libpjsua2maui.mcp.stdio    Local dotnet-tool / stdio host
  ├─ src/libpjsua2maui.mcp.http     HTTP MCP host / container entrypoint
  ├─ tests/libpjsua2maui.mcp.unittests       Core/unit and focused host tests
  └─ tests/libpjsua2maui.mcp.integrationtests  Production-flow and transport integration tests
```

The shared project owns package acquisition, metadata extraction, indexing, symbol models, query services, MCP tool/resource definitions, provenance, and validation rules. Hosts own only startup, configuration, dependency composition, and transport-specific protocol integration.

Phase 2 enrichment remains in the shared knowledge pipeline. `KnowledgeRelationship` uses typed node references so managed, generated SWIG/wrapper, native pjproject, native artifact, textual, and unknown nodes are not conflated. `LifecycleFact` records static evidence about ownership, handles, disposal, callbacks, dependencies, ordering, and threading constraints. Each fact carries package/source provenance and source locations where available; runtime status is separate and remains `NotValidated` until runtime evidence exists. Partial, unknown, and conflicting facts are representable; no mapping or runtime guarantee is inferred from names alone.

## Hybrid deployment

The stdio executable is the local/offline distribution. It should be usable by an agent without a network dependency after its package knowledge is installed/bundled. The HTTP application is the centralized distribution and is packaged as a Docker image for GHCR. Both hosts must invoke the same shared implementation.

Do not create separate tool implementations for stdio and HTTP. If transport libraries impose different registration mechanisms, adapt them at the host boundary.

## Test project boundary

The solution has separate unit-test and integration-test projects: `tests/libpjsua2maui.mcp.unittests` and `tests/libpjsua2maui.mcp.integrationtests`. Tests are organized by production boundary within the applicable test project:

```text
tests/libpjsua2maui.mcp.unittests/ and tests/libpjsua2maui.mcp.integrationtests/
├─ MCP/
│  ├─ TestSupport/
│  │  ├─ Fixtures/
│  │  ├─ Mocks/
│  │  ├─ Fakes/
│  │  └─ Helpers/
│  ├─ ... MCP/Core tests
├─ Http/
│  ├─ TestSupport/
│  │  ├─ Fixtures/
│  │  ├─ Mocks/
│  │  ├─ Fakes/
│  │  └─ Helpers/
│  └─ ... HTTP host tests
└─ Stdio/
   ├─ TestSupport/
   │  ├─ Fixtures/
   │  ├─ Mocks/
   │  ├─ Fakes/
   │  └─ Helpers/
   └─ ... stdio host tests
```

`MCP`, `Http`, and `Stdio` are the test project's three top-level areas. Fixtures, mocks, fakes, stubs, and helpers should remain scoped to the area whose boundary they support. Shared test infrastructure should be introduced explicitly and documented rather than created implicitly through cross-area dependencies.

## Knowledge pipeline

```text
published libpjsua2maui.nupkg
        │
        ├── assemblies / C# metadata
        ├── XML documentation
        ├── generated SWIG artifacts when packaged
        └── package metadata
                 │
                 ▼
          versioned knowledge model
                 │
        ┌────────┴────────┐
        ▼                 ▼
   query services      MCP resources
        │                 │
        └────────┬────────┘
                 ▼
       stdio host / HTTP host
```

Repository source and pjproject source may enrich the model, but package artifacts remain the primary contract for what consumers can actually install.

## Native boundary

The C# API is generated/wrapped through SWIG and ultimately reaches native pjproject binaries compiled for MAUI platforms. The MCP must therefore model the chain:

`consumer C# -> generated SWIG C# -> SWIG/native wrapper -> pjproject C/native platform binary`.

Native execution is outside the initial scope. The MCP should explain and map the native relationship rather than attempt to load platform-specific native binaries inside the Linux HTTP container.

## Phase 2C native evidence

The source inspector correlates P/Invoke entry points with platform-local generated wrappers and subsequent pjproject declarations/implementations. For pjproject overload families, association by type and member name is sufficient when supported by the wrapper invocation; signatures are preserved when available, but exact overload selection is not required. Sibling overloads must not create artificial ambiguity.

Native architecture classification is derived from the package-relative artifact path and RID (for example, `runtimes/<rid>/native/...`). It does not require loading binaries, inspecting ELF/Mach-O/PE headers, or invoking `nm`, `llvm-nm`, `dumpbin`, or `llvm-readobj`. An architecture absent from a package inventory is a distribution fact when the package contents establish that absence; it is distinct from an artifact whose architecture cannot be identified.

## Version and platform isolation

Every indexed symbol must be associated with a package version. Platform-specific information must identify target framework/RID/architecture when known. Never merge incompatible versions or infer platform support from a symbol's existence alone.

## Dependency direction

The shared project must not reference ASP.NET hosting types. The HTTP host may reference the shared project. The stdio host may reference the shared project. Shared abstractions must remain usable by both.

The test project may reference all three production projects, but production projects must never reference the test project.
