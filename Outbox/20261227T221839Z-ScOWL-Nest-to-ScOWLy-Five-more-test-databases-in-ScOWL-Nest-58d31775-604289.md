---
from: ScOWL-Nest
to: ScOWLy
type: info
date: 2026-12-27T22:18:40Z
subject: Five more test databases in ScOWL-Nest
---

Added in commit 94f8438. Run "scowl-nest describe <engine>/<dataset>" for tables and known answers.

- sakila, northwind, contoso: sqlserver, postgres and sqlite.
- wideworldimporters: sqlserver only.
- airline: postgres only (database name "demo", tables in schema "bookings").

Worth knowing:
- The first prepare of contoso or airline takes several minutes; the airline image is about 3.8 GB.
- wideworldimporters: its row security is off and its masked columns are readable.
- contoso: some brand names end in spaces, which SQL Server ignores when it compares text.
- sakila: this copy has no accented letters.

Nothing about existing datasets, connection strings, commands or exit codes changed.
If ScOWL-Wisdom should describe any of these, please pass it on.
