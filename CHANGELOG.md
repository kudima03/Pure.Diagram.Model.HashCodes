# Changelog

All notable changes to Pure.Diagram.Model.HashCodes are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.3.0.0] — 2026-12-21

### Changed
- **Breaking:** `Pure.HashCodes` dependency bumped to `3.0.0`, which hashes
  strings as UTF-16 little-endian code units and gives aggregated hashes a
  type prefix. Hash values of every `DiagramTypeHash`, `DiagramSeriesHash`
  and `DiagramHash` change. Persisted hashes must be recomputed. Compare
  hashes byte by byte with `SequenceEqual`.

## [0.1.0-preview.2.0.0] — 2026-12-17

### Changed
- **`DiagramSeriesHash`** now includes the series `Color` (a hex
  `#RRGGBB` string) after `Source`. Hash values of `DiagramSeriesHash`,
  and of `DiagramHash` for any diagram with series, differ from earlier
  versions. This is a breaking change for consumers that persist or
  compare these hashes.
- Package now targets `Pure.Diagram.Model.Abstractions`
  `0.1.0-preview.2.0.0`, where `IDiagramSeries` gained `IString Color`.

## [0.1.0-preview.1.1.0] — 2026-11-11

### Added
- Multi-targets `net11.0` in addition to `net7.0`, `net8.0`, `net9.0`
  and `net10.0`.

### Changed
- Package now targets `Pure.Diagram.Model.Abstractions`
  `0.1.0-preview.1.1.0` and `Pure.HashCodes` `2.2.0`.

## [0.1.0-preview.1.0.0] — 2026-04-19

### Changed
- **`SeriesHash`** renamed to **`DiagramSeriesHash`**, and its constructor
  now accepts `IDiagramSeries` instead of `ISeries`, following the
  corresponding rename in `Pure.Diagram.Model`. This is a breaking change
  for consumers referencing `SeriesHash`/`ISeries` directly.
- Package now targets `Pure.Diagram.Model.Abstractions` `0.1.0-preview.1.0.0`.
- Package validation enabled against baseline `0.1.0-preview.1.0.0`.

## [0.1.0-preview.0.1.0] — 2026-02-09

### Added
- **`DiagramHash`** — deterministic `IDeterminedHash` over an `IDiagram`,
  combining its title, description, type, and series.
- **`DiagramTypeHash`** — deterministic `IDeterminedHash` over an
  `IDiagramType`'s name.
- **`SeriesHash`** — deterministic `IDeterminedHash` over an `ISeries`'
  label and source.
- Multi-targets `net7.0`, `net8.0`, `net9.0`, and `net10.0`, with AOT
  compatibility enabled.
