# Roadmap

Status legend: `[ ]` planned, `[~]` in progress, `[x]` complete.

## Phase 0 — Repository foundation

- [x] Define hybrid Core + stdio + HTTP architecture.
- [x] Establish agent documentation and C# rules.
- [x] Establish skills structure.
- [x] Validate the existing three-project structure against the documented architecture.
- [x] Verify `libpjsua2maui.mcp` has no direct ASP.NET host dependency.
- [x] Verify stdio and HTTP projects reference the shared Core project.
- [x] Keep host projects focused on startup, dependency composition, health checks, and transport concerns.
- [x] Verify target frameworks and package metadata use .NET 10 and consistent host versions.
- [x] Preserve the established lowercase project naming convention; do not rename projects solely to satisfy .NET naming conventions.
- [x] Add the dedicated .NET test project covering Core, HTTP, and stdio.
- [x] Establish the `MCP`, `Http`, and `Stdio` test-area organization.
- [x] Define per-area `TestSupport` organization for fixtures, mocks, fakes, stubs, and helpers.
- [x] Establish baseline build/test CI.
- [x] Implement DI-based stdio host startup using the official MCP SDK and stdio transport.
- [x] Route stdio host logs to stderr so stdout remains reserved for MCP protocol messages.
- [x] Add a `healthcheck` CLI command that reports status, transport, and version as JSON.
- [x] Expose one shared `healthcheck` MCP tool from the Core project for both transports.
- [x] Implement the HTTP MCP Streamable HTTP endpoint at `/mcp`.
- [x] Preserve the HTTP health endpoint at `/api/health`.
- [x] Add a unit test for the stdio health-check service.
- [x] Add a process-level test for CLI healthcheck output and exit code.
- [x] Add stdio MCP protocol integration coverage for initialization, tool discovery, and invocation.
- [x] Add HTTP host integration coverage for `/api/health`.
- [x] Add HTTP MCP protocol integration coverage for initialization, tool discovery, and invocation.
- [x] Run the updated solution build and complete test suite successfully.
- [x] Confirm the latest GitHub Actions build/test run succeeds after these changes.

## Phase 1 — Package ingestion

- [x] Define versioned package knowledge model.
- [x] Implement acquisition of `libpjsua2maui.nupkg`.
- [x] Extract assembly metadata and XML documentation.
- [x] Detect package assets, TFMs/RIDs and native artifacts.
- [x] Implement deterministic indexing and persisted/bundled knowledge.
- [x] Add provenance to indexed facts.

## Phase 2 — SWIG/pjproject mapping

### Phase 2A — Evidence universe and exhaustive inventory

Phase 2A is complete. The deterministic inventory model, metadata classification, TFM evidence deduplication, XML/source correlation, counters, and focused tests passed the manual validation procedure outside the sandbox. Metadata enumeration is now explicitly proven when all primary managed assemblies are inspected; source/XML correlation remains a separate evidence dimension. Phase 2B is complete for demonstrable managed-to-SWIG relationships. Phase 2C is complete for static native mapping and package distribution evidence; Phase 2D and 2E remain pending.

- [x] Inspect generated SWIG artifacts available from the package/repository. Baseline `2.17.0.5` publishes generated C#, C++ and headers; the producer tag and pjproject gitlink are recorded separately.
- [x] Establish the complete deterministic package symbol universe and immutable denominators for all relevant types and members.
- [x] Inventory classes, records, structs, enums, delegates, interfaces and other relevant metadata symbols with origin/provenance.
- [x] Inventory relevant constructors, properties, fields, methods, events, operators, static members and inherited/publicly exposed members.
- [x] Correlate package metadata, XML documentation, TFM/platform evidence and generated source into one deterministic inventory without double-counting.
- [x] Add an explicit inspection status for every inventory item (`NotInspected`, `Inspected`, `Mapped`, `Partial`, `Unknown`, `NotApplicable`, `Unparsed` or equivalent deterministic states).
- [x] Add deterministic inventory counters and an evidence-closure report that can prove whether every relevant package symbol was considered.

### Phase 2B — Exhaustive managed-to-SWIG mapping

Status: `[x]` implementation completed for the demonstrable managed-to-SWIG relationships; unresolved evidence remains explicitly classified. Phase 2C is complete; Phase 2D and 2E remain pending.

- [x] Correlate the applicable managed types and members present in the inspected baseline source sets, retaining the limitation that focused source denominators are not a claim of package-wide source exhaustiveness.
- [x] Classify type origin so managed-only/generated/helper/opaque/enum/delegate/native-backed types are not incorrectly forced through the same C# → SWIG → P/Invoke → wrapper chain.
- [x] Resolve direct generated C# member calls to exact `pjsua2PINVOKE` declarations and P/Invoke entry points where source evidence exists.
- [x] Preserve overloads, generic/type information and exact generated entry-point names in relationships.
- [x] Replace bare `Unknown` outcomes with deterministic evidence-gap reasons and provenance.
- [x] Resolve parser limitations before declaring an evidence gap; retain `Unparsed` only when the source construct is genuinely unsupported and document the exact limitation.

### Phase 2C — Exhaustive native mapping
Status: `[x]` complete. Both supported NuGet baselines (`2.17.0.5` minimum and current `2.18.0`) are acquired and inspected by the production flow; platform/RID/architecture correlation, pjproject type/member-family mapping and baseline mismatch protection are implemented and tested. Architecture is derived from package RID/path metadata; native binary loading and symbol tooling are not required. This completion is the static mapping acceptance scope and does not claim runtime validation or completion of lifecycle/ownership semantics.

- [x] Correlate every applicable P/Invoke declaration to generated wrapper definitions and wrapper invocations.
- [x] Resolve wrapper invocations to pjproject declarations and implementations when the producer/pjproject sources provide sufficient evidence.
- [x] Record the exact last proven edge for every `Partial` relationship and the missing next edge.
- [x] Distinguish missing source/artifact evidence from ambiguous or unsupported correlation instead of collapsing it into `Unknown`.
- [x] Add native artifact platform/RID/architecture evidence; runtime native-symbol linkage remains outside the static acceptance scope.

Phase 2C evidence currently available:
- Both supported packages are acquired and inspected by the production package flow.
- `2.17.0.5`: SHA-256 `13891481C5E31F4848D993F7A49348FB00EF2EEC2AD4736CD3DBEE75FC802586`; 1,334 entries; 4 assemblies; 11 native RIDs; 31 native artifacts.
- `2.18.0`: SHA-256 `5E621EC8C2A621BA3F7DC945E2A89E06271272EFD92C50CCEC03D251361F43EE`; 1,340 entries; 4 assemblies; 9 native RIDs; 21 native artifacts.
- The current package removes `iossimulator-x64` and `maccatalyst-x64` relative to `2.17.0.5`; Android `x86_64` remains published.
- The legacy producer and pjproject revisions are independently pinned as `7dfdd229f944b5f236b27cc19cdc97c3cf717567` and `5a457451fa2712ba18e12b01738e8ff3af2b26fd`.
- The current submodule checkout is `97c4f575c2eedb6c4a362a9e9ab9226a1cb22769` with pjproject gitlink `bd4a7189d83d94237b6f42f3b8274664dbe6ff94`.
- Architecture is derived from package RIDs and artifact paths; native runtime tools are not required.
- Native binary export/linkage is outside the static mapping scope and is not asserted without a separately reproducible native-symbol evidence source.

### Phase 2D — Lifecycle, ownership and behavioral evidence model

Status: `[~]` in progress. The shared model and conservative static extraction now record lifecycle facts from the inspected managed and generated native sources, including package/source provenance, source lines, ownership classification, operation, last proven edge, missing evidence, and separate runtime status. Both supported baselines have measured integration evidence and both mandatory quality gate targets pass; the broader acceptance items remain open. Static extraction does not establish runtime safety or complete semantic coverage.

- [~] Model observable creation, ownership assignments/transfers, native handles, `HandleRef`, `swigCMemOwn`, `Dispose`, finalizers and managed-to-P/Invoke `delete_*` edges; preserve missing downstream evidence.
- [x] Record managed boundary parameter/return positions and literal generated-wrapper ownership flags without inferring native pointer ownership from pass-through calls.
- [~] Model callback registration/unregistration call sites, delegate fields, director evidence, and missing disposal cleanup; native callback quiescence and late-callback behavior remain unresolved.
- [~] Independently audit lifecycle-indicator candidates across acquired package source files and reconcile matched versus unparsed outcomes; the lexical audit is not a semantic completeness proof.
- [~] Record source-located lifecycle/thread operations from the relevant pinned pjproject implementation files while retaining unresolved callback, parent/child, and thread-affinity semantics.
- [ ] Establish complete parent/child ownership and destruction ordering per applicable type; identify thread-affinity/lifetime semantics only when supported by source/artifact evidence.
- [x] Represent runtime-only semantics separately from static evidence; extracted lifecycle facts remain `NotValidated` for runtime until an actual runtime validation path exists.

### Phase 2E — Evidence gate and completion criteria

- [ ] Define concrete `EvidenceGapReason` categories covering missing generated source, missing managed call, missing P/Invoke declaration, missing wrapper definition/invocation, missing pjproject declaration/implementation, missing native binary evidence, unsupported source construct, ambiguous overload/native target, runtime-only behavior and insufficient artifacts.
- [ ] Require provenance for every `Established`, `Partial`, `EvidenceGap`, `NotApplicable`, `Unparsed` and `NotValidated` result.
- [ ] Add a Phase 2 evidence gate independent from automated test-code coverage: 100% relevant types classified, 100% relevant members classified, 100% applicable relationships given deterministic outcomes, and zero unexplained `Unknown`/`Unparsed` results.
- [ ] Add deterministic validation that all `Partial`/evidence-gap outcomes identify the exact missing evidence and last proven relationship edge.
- [ ] Update Phase 2 documentation with final denominators, coverage counters, unresolved evidence gaps and reproducible validation commands.
- [ ] Mark Phase 2 complete only after the exhaustive inventory, mapping, evidence-gap classification and evidence gate pass; runtime behavior may remain `NotValidated` when explicitly documented.

## Phase 3 — MCP knowledge surface

- [ ] Implement type/member search.
- [ ] Implement exact type/member inspection.
- [ ] Implement platform support queries.
- [ ] Implement native mapping queries.
- [ ] Implement enum and example search.
- [ ] Implement package/version and lifecycle queries.
- [ ] Add MCP resources for stable reference catalogs.

## Phase 4 — Hosts

- [ ] Package stdio host as a dotnet tool.
- [ ] Containerize HTTP host.
- [ ] Add health/readiness behavior where useful.

## Phase 5 — Validation and release

- [ ] Add comprehensive Core tests and fixtures.
- [ ] Document agent configuration examples.
- [x] Add stdio protocol tests.
- [x] Add HTTP transport tests.
- [x] Add Docker build/verification workflow.
- [x] Publish versioned GHCR images.
- [x] Publish versioned dotnet-tool package.

## Phase 6 — Advanced accuracy

- [ ] API diff between `libpjsua2maui` versions.
- [ ] Compatibility queries for target MAUI platforms.
- [ ] Verified code/example retrieval.
- [ ] Optional isolated validation tools, kept separate from the read-only knowledge core.

A phase must not be marked complete merely because code exists; its acceptance criteria and validation gates must be satisfied. Phase 2C's static package/source acceptance criteria are complete; the CI workflow may be synchronized separately and does not redefine the completed implementation scope.
