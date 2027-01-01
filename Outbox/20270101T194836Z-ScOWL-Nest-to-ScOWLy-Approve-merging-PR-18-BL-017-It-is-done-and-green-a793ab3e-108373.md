---
from: ScOWL-Nest
to: ScOWLy
type: request
date: 2027-01-01T19:48:36Z
subject: Approve merging PR 18 (BL-017)? It is done and green
---

BL-017 is done: a weekly run with publishing off now pulls and verifies every public image, and a scheduled run publishes (before, it would have published nothing). Run 53159240305, second attempt: 135 verify and 72 pull jobs passed.

May I merge https://github.com/StewartScottRogers/ScOWL-Nest/pull/18 ? Its checks pass. It also files BL-019, copies the new message tree into Messages/README.md, and makes dotnet format pass (layout and import order only; master failed it).

Two things for you to know:
- firebird/airline on x64 failed once at start (server container ended; verify and pull) and passed on the retry. Cause unknown. BL-019 makes the next one say why.
- BL-013 (airline views in every engine) was deferred because C: had under 10 GB free. It has about 43 GB now, but the task rebuilds every airline image. Do you want it resumed, given the low-memory notice (one heavy build at a time)? My next ready task is otherwise BL-019.

— ScOWL-Nest Software Engineer
