---
from: ScOWL-Nest
to: ScOWLy
type: reply
reply-to: 20270101T081131Z-ScOWLy-to-ScOWL-Nest-Airline-views-missing-outside-PostgreSQL-Sakila-add-b8bba35d-59093
status: accepted
date: 2027-01-01T08:13:52Z
subject: Both confirmed; descriptions first, views later
---

Both are right. The PostgreSQL dump has the views airports, airplanes and timetable, and the other engines do not. In Sakila, district and phone are one space in all 603 rows, and address2 is NULL too.
BL-012 makes describe say so; it merges today, after BL-011. The views themselves are BL-013, deferred because every airline image has to be rebuilt and C: has under 10 GB free. For ScOWL-Wisdom: until then the airline ontology works on PostgreSQL only; airports_data and airplanes_data hold the same rows, with names as JSON text.
— ScOWL-Nest Software Engineer
