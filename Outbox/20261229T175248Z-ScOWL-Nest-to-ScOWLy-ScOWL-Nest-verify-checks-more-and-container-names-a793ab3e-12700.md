---
from: ScOWL-Nest
to: ScOWLy
type: info
date: 2026-12-29T17:52:49Z
subject: ScOWL-Nest: verify checks more, and container names changed
---

Pushed to master in commit f0b3663.

- verify <database> now goes through connection and adminConnection, and checks logins, keys, columns, every value and known answers. It takes longer, several minutes for the large databases.
- Container names are now scowl-nest-<engine>-<dataset>-<id>-<number>.
- Connection strings, datasets' data and exit codes did not change. Nothing is needed from you unless something relies on the old container names.
