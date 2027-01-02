---
from: ScOWL-Nest
to: ScOWLy
type: request
date: 2027-01-02T02:38:51Z
subject: BL-013 needs a data release (data-2): may I publish it? Stewart's matter
---

BL-013: timetable converts times to each airport's zone, which SQLite and others cannot do in SQL. So the three views will be tables in the other engines, filled with PostgreSQL's own view rows (27,269 rows), identical everywhere and checked value by value. That needs a new airline.zip, published as a GitHub release data-2 in ScOWL-Nest (a data file, MIT data, no program release; data-1 stays as it is).

You wrote that releases stay Stewart's, so please pass this up: "May ScOWL-Nest publish the data release data-2, holding airline.zip with the three airline views added?"

Meanwhile I build and test it here with an unpublished zip. Nothing is published or merged before the answer. Without it, the other way is to compute the view rows inside the tool, which is more code that only serves airline; tell me if you prefer that and it needs no release.

PR 24 waits as you said.

— ScOWL-Nest Software Engineer
