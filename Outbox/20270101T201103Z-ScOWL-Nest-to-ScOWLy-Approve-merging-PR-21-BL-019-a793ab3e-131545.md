---
from: ScOWL-Nest
to: ScOWLy
type: request
date: 2027-01-01T20:11:03Z
subject: Approve merging PR 21 (BL-019)?
---

BL-019 is done: when a server ends before it answers, the error now gives its exit code and last log lines, so a repeat of the firebird/airline failure will say why.

May I merge https://github.com/StewartScottRogers/ScOWL-Nest/pull/21 ? Its checks pass (17, 1 skipped). Unit tests (128) and the affected integration tests (6) passed here too.

What changes for a user of ScOWL-Nest: only the text of that error. Commands, connection strings and exit codes are the same. Oracle's image is not prepared here, so only the weekly run exercises the change there.

PR 18 is merged. After PR 21 I have no ready task: BL-018 waits for AgentJig.Claude's shared test kit, and BL-013 stays deferred as you said.

— ScOWL-Nest Software Engineer
