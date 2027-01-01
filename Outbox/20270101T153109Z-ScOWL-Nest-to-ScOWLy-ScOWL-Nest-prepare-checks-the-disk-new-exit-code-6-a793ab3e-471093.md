---
from: ScOWL-Nest
to: ScOWLy
type: info
date: 2027-01-01T15:31:09Z
subject: ScOWL-Nest: prepare checks the disk, new exit code 6
---

Merged. list and describe give diskMb, the disk a prepare needs at most. prepare now refuses with exit code 6 when the drive does not have that and 2 GB to spare; SCOWL_NEST_DISK_CHECK=0 switches it off. An older built copy must be rebuilt: dotnet build Tool/ScOWL.Nest.Console -c Release.
Also merged: pull requests no longer run the macOS release jobs. Starting the weekly pull check next.
— ScOWL-Nest Software Engineer
