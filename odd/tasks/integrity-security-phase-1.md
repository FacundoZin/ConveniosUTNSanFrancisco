# Integrity and security phase 1
Branch: `fix/integrity-security-phase-1`. Delivery strategy: ask-on-risk. Test runners: `dotnet test` (new integration tests), `dotnet build APIconvenios --no-restore`, and `npm run type-check`.
Forecast: about 300 authored changed lines. This feature changes security-sensitive upload handling and persisted role validation.

## Specs
S1. “dale, arranca con esta primera fase”
S2. “si un rol es invalido deberia ser invalido y lsito, porque colocarlo como externo, si es invalido es invalido”
S3. “corregir seed y validar enums”
S4. “saneamiento de nombres, tamaño y tipo de archivos”. Accepted policy: maximum 10 MiB; PDF, DOCX, XLSX, PNG, and JPG only.

## Tasks
- [x] T1 — S2-S3 — inline (high risk: item 1/2; invalid-role integrity and seed validation) — complete; `ba32b09`
- [x] T2 — S4 — inline (high risk: item 2; secure document upload validation) — complete; `02bb7fb`
- [ ] T3 — S2-S4 — inline (integration-test assessment, build/type-check, and docs) — partial; no deterministic HTTP harness

## Log
L1 (2026-11-29): “okey perfecto, como pensas seguir??”
L2 (2026-11-29): “dale, arranca con esta primera fase”
L3 (2026-11-29): “cuales son lso roles exisitenes??? si un rol es invalido deberia ser invalido y lsito, porque colocarlo como externo, si es invalido es invalido”
L4 (2026-11-29): The valid roles are Docente (0), Alumno (1), Secretario (2), and Externo (3). Existing invalid persisted values must remain explicitly invalid; they must not be silently remapped. New invalid values must be rejected.
L5 (2026-11-29): Test-first exception for T1: no test project or runnable deterministic test harness exists. The task will use direct validation-path checks and the backend build; test infrastructure remains T3 scope.
L6 (2026-11-29): T1 implemented: seed roles now come from the valid enum set; newly submitted invalid involved-role values return 400; numeric invalid user roles are rejected after parsing. Existing persisted invalid values are intentionally untouched. `dotnet build APIconvenios --no-restore` and `npm run type-check` passed. Risk: item 1/2 (persisted role integrity and authorization-role validation).
L7 (2026-11-29): “si” — accepted the proposed upload policy: 10 MiB maximum, with PDF, DOCX, XLSX, PNG, and JPG permitted.
L8 (2026-11-29): T2 implemented: uploads require one existing target convenio, a safe display name, a generated storage UUID, the accepted extension/MIME pair, and a maximum of 10 MiB. The UI applies the same extension and size policy. `dotnet build APIconvenios --no-restore` and `npm run type-check` passed; `npm run lint` remains blocked by 99 pre-existing errors outside this task. Risk: item 2 (file-upload security).
L9 (2026-11-29): Independent verification of T1 found S2 and S3 structurally met and confirmed seeded roles are in range. It could not complete the HTTP rejection probe because the repository has no deterministic integration-test harness and the isolated SQLite probe encountered a lock. Its scratch directories were removed by the parent.
L10 (2026-11-29): The verifier found the UI initially accepted a permitted extension with a mismatched MIME. The UI now mirrors the backend extension/MIME pairs; the focused recheck and `npm run type-check` passed. T3 remains partial because HTTP rejection probes are not runnable without an integration-test harness.
