# Phase 2C native mapping baseline report

Acquisition date: 2026-12-09

## Baseline 2.17.0.5

- SHA-256: `13891481C5E31F4848D993F7A49348FB00EF2EEC2AD4736CD3DBEE75FC802586`
- Producer SHA: `7dfdd229f944b5f236b27cc19cdc97c3cf717567`
- pjproject SHA: `5a457451fa2712ba18e12b01738e8ff3af2b26fd`
- Entries: 1,334
- TFMs: `net10.0-android36.0`, `net10.0-ios26.0`, `net10.0-maccatalyst26.0`, `net10.0-windows10.0.19041`
- RIDs: `android-arm`, `android-arm64`, `android-x86`, `android-x86_64`, `ios-arm64`, `iossimulator-arm64`, `iossimulator-x64`, `maccatalyst-arm64`, `maccatalyst-x64`, `win-arm64`, `win-x64`
- Managed assemblies: 4
- Source entries: 1,274
- P/Invoke declarations: 13,256
- Native artifacts: 31
- Established relationships: 58,408
- Partial relationships: 16,373
- Unknown relationships: 10,928
- Conflicting relationships: 0

## Baseline 2.18.0

- SHA-256: `5E621EC8C2A621BA3F7DC945E2A89E06271272EFD92C50CCEC03D251361F43EE`
- Producer SHA: `97c4f575c2eedb6c4a362a9e9ab9226a1cb22769`
- pjproject SHA: `bd4a7189d83d94237b6f42f3b8274664dbe6ff94`
- Entries: 1,340
- TFMs: `net11.0-android37.0`, `net11.0-ios27.2`, `net11.0-maccatalyst27.2`, `net11.0-windows10.0.19041`
- RIDs: `android-arm`, `android-arm64`, `android-x86`, `android-x86_64`, `ios-arm64`, `iossimulator-arm64`, `maccatalyst-arm64`, `win-arm64`, `win-x64`
- Managed assemblies: 4
- Source entries: 1,290
- P/Invoke declarations: 13,504
- Native artifacts: 21
- Established relationships: 59,484
- Partial relationships: 16,681
- Unknown relationships: 11,128
- Conflicting relationships: 0

## Architecture comparison

| Architecture/RID | 2.17.0.5 | 2.18.0 |
| --- | --- | --- |
| Android arm | Published | Published |
| Android arm64 | Published | Published |
| Android x86 | Published | Published |
| Android x86_64 | Published | Published |
| iOS device arm64 | Published | Published |
| iOS simulator arm64 | Published | Published |
| iOS simulator x64 | Published | Removed |
| MacCatalyst arm64 | Published | Published |
| MacCatalyst x64 | Published | Removed |
| Windows arm64 | Published | Published |
| Windows x64 | Published | Published |

The removals of `iossimulator-x64` and `maccatalyst-x64` are package-distribution differences, not native inspection failures. Architecture is classified from RID/path metadata and does not require binary loading or native symbol tools.

The machine-readable report is persisted at `tests/libpjsua2maui.mcp.integrationtests/TestResults/phase2c-baselines.json`.
