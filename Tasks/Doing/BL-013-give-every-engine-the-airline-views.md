---
id: BL-013
title: Give every engine the airline views
priority: Normal
assignee: Claude
depends-on: []
touches: [Datasets, Engines, Tool]
created: 2027-01-01
completed:
---
# BL-013: Give every engine the airline views

## Goal

`bookings.airports`, `bookings.airplanes` and `bookings.timetable` can be queried in every engine.

## Context

ScOWL-Wisdom's airline ontology uses the views, so it works on PostgreSQL only (their BL-015). The definitions are in the
backup that `Datasets/airline/dataset.json` names. This means rebuilding every airline image, which ScOWLy asked to leave
until disk space is freed on the factory computer.

## Acceptance criteria

- [ ] `scowl-nest verify <engine>/airline` checks the three views in every engine.
- [ ] `differences` no longer calls the views PostgreSQL only.

## Notes

## Log

- 2027-01-01: Created.
- 2027-01-01: Backlog -> Deferred. Needs images rebuilt, and C: has under 10 GB free
- 2027-01-01: Deferred -> Backlog. ScOWLy took it off hold: C: has room again
- 2027-01-01: Backlog -> Doing. Criteria at claim: 9b37460c 07750b47.
