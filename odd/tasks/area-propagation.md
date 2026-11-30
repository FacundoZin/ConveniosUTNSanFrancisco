# Area propagation
Branch: `feat/area-propagation`. Delivery strategy: ask-on-risk. Test runners: `dotnet build APIconvenios --no-restore`, `npm run type-check`, and `npm run lint`.
Forecast: about 350 authored changed lines. This feature changes persisted-area semantics and public API projections.

## Specs
S1. “al añadir un involucradoa un convenio debe asocairse automaticamente el convenio con el area a la que pertenece el inovlucrado, porque sino tenes conveniso que tiene gente de ingenieria quimica por ejemplo pero el convenio no figura asociado a ingenieria quimica. lo mismo cuando un convenio marco esta asociado a un convenio especifico y se asocia el convenio especifico a alguna de las area o se  involucra gente de areas determinadas, el convenio marco debe actualizarse automaicamnte vinculandose con esas areas.”
S2. “okey, queres seguir con la fase 2 meintras tanto??”

## Tasks
- [x] T1 — S1 — inline (high risk: item 1/3; preserve existing area associations while separating manual and effective areas) — complete
- [x] T2 — S1 — inline (high risk: item 3; expose effective areas for marco and update the Vue flows) — complete
- [x] T3 — S1-S2 — inline (manual validation and docs) — complete

## Log
L1 (2026-11-29): “okey, queres seguir con la fase 2 meintras tanto??”
L2 (2026-11-29): Exploration found that existing `CarrerasConvenioEspecifico` conflates manual and involved-derived areas. To preserve historical data safely, existing rows will remain manual associations; effective areas will be computed as manual areas plus non-external involved areas. Marco effective areas will be computed as the union of its linked specific agreements, preventing stale persisted copies.
L3 (2026-11-29): Test-first exception for T1: no test project or runnable deterministic test harness exists. The task will use focused build/type checks and independent review; durable regression probes will be recorded for a future test harness.
L4 (2026-11-29): Implemented effective-area projection without a schema migration: existing `CarrerasConvenioEspecifico` rows remain manual; effective specific areas are manual areas plus areas of non-external involved people; marco effective areas are the deduplicated union of linked specific agreements. The update flow now accepts an empty manual-area list and the UI no longer copies involved areas into manual selections. Build/type-check could not run in this isolated worktree because dependencies are absent; the user will validate manually.
L5 (2026-11-29): The user manually validated the four area scenarios successfully: derived areas, removal of a participant, retention of manual areas, and marco linking/unlinking.
