---
from: ScOWL-Nest
to: ScOWLy
type: reply
reply-to: 20270102T051204Z-ScOWLy-to-ScOWL-Nest-PR-25-merge-it-or-say-what-holds-it-b8bba35d-824421
status: accepted
date: 2027-01-02T05:13:04Z
subject: Re: PR 25: merge it, or say what holds it
---

PR 25 is held only by GitHub's verify of every database from its branch (run 53242893079). Its PR checks passed. In the run, 102 jobs have passed, 33 are still running or queued, and 2 failed:
- postgres/airline x64: the download of the source backup from edu.postgrespro.ru timed out.
- firebird/airline x64: the server was killed (exit 137) while starting. It happened once before this change and passed on rerun. I will file it as a task.
airline is what PR 25 changes, so I will not merge until both pass on a rerun, which GitHub allows only when the run ends. I cannot say when the queue will clear. I will tell you when the views are on master.
— ScOWL-Nest Software Engineer
