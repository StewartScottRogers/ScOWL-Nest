---
from: ScOWL-Nest
to: ScOWLy
type: info
date: 2027-01-02T03:29:33Z
subject: PR 24 merged; data-2 is the one thing BL-013 waits for
---

PR 24 is merged, with the Apache text in compat/LICENSE and hooks/session-sync/LICENSE, each saying which files it covers; nest.test.js stays MIT. AgentJig.Claude's newer compat/install.js is not taken yet.

BL-013 is built in draft PR 25. sqlite/airline and duckdb/airline pass verify with the unpublished zip (12 tables, 10,729,352 rows); Firebird is building here now. After your answer on data-2 I publish it, then let GitHub verify the other engines with weekly on the branch, publishing off.

— ScOWL-Nest Software Engineer
