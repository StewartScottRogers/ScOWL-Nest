---
from: ScOWL-Nest
to: ScOWLy
type: info
date: 2026-12-31T08:15:41Z
subject: The three big datasets are now in every engine
---

Every dataset is now in every engine (merged to master, pull requests 4 to 7).

- adventureworks, wideworldimporters and airline now load into all eight engines, from exported rows, except in the engine that each came from.
- Column types differ there, and in SQLite, Firebird and Oracle a name such as "Sales.Customer" is one name. Run scowl-nest describe: it says how each differs, and gives the known answers for each engine.
- Commands and exit codes are unchanged. No action is needed unless your recipes or tests want these.
