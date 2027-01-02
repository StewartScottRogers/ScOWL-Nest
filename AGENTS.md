# ScOWL-Nest

**Purpose: ScOWL-Nest gives agents loaded, throwaway test databases, any mix, in parallel. It holds no ontology files and knows nothing about ScOWL's questions.**

Its users are AI programming agents, above all those testing [ScOWL](https://github.com/StewartScottRogers/ScOWL) and writing recipes in [ScOWLy](https://github.com/StewartScottRogers/ScOWLy). When a choice helps an agent and costs a person a little, choose the agent.

## Use it

Run `./scowl-nest` (in PowerShell or cmd: `.\scowl-nest`) from this folder, or by its full path from anywhere. Needs the .NET 10 SDK; server databases also need Docker with Linux containers.

| Command | What it does |
|---|---|
| `scowl-nest list` | Every database, and whether it is prepared on this computer |
| `scowl-nest describe <database> [table]` | Its tables with row counts, and known answers; with a table, its columns |
| `scowl-nest prepare <database>...` | Once per computer: downloads or builds the image or file. Takes minutes the first time, so run it in the background |
| `scowl-nest up <database>... [--minutes 60]` | Starts fresh copies, waits until each answers a query, prints an ID and connection strings |
| `scowl-nest status` | The sets that are running now, on this computer |
| `scowl-nest down <id>` | Stops one set. Only stop a set you started. An ID that is not running gives exit code 0 and a `note`, because the set may have stopped itself |
| `scowl-nest verify <database>` | Starts a private copy, checks its logins, keys, columns, every value and known answer through `connection` and `adminConnection`, and stops it. The largest databases take many minutes |

- A database is `<engine>/<dataset>`, such as `postgres/chinook`. Name several, or the same one twice, in one `up`. The engines are `sqlserver`, `postgres`, `mariadb`, `mysql`, `firebird` and `oracle`, which run in Docker, and `sqlite` and `duckdb`, which are files and need none.
- In Firebird and Oracle, put every table and column name in double quotes, also small ones: `"film"`. MariaDB and MySQL take double quotes too, and compare text without regard to case or accents.
- `oracle/gaps` and `oracle/names` differ from the other engines: Oracle takes empty text for a missing value, and the column `Say "What"]` is `Say 'What']` there. `describe` says so and gives Oracle's known answers.
- A dataset has the same tables, columns and rows in every engine. The three views of `airline` are tables in the other engines, which hold the views' rows. `describe` gives an engine's `differences` and its known answers: run it before you write a query.
- Three datasets come as a backup or dump: `adventureworks` and `wideworldimporters` (SQL Server) and `airline` (PostgreSQL). Every other engine loads them from exported rows, so there: column types differ, special types are text, a moment is in UTC (at most 6 digits of a second, 4 in Firebird), and in SQLite, Firebird and Oracle, which get no schemas, `"Sales.Customer"` is one name. Oracle stores empty text as NULL, or as one space where a column must have a value. After a backup changes, run `scowl-nest export` and publish a new `data-<n>` release.
- A first `prepare` that builds `airline`, `wideworldimporters` or `contoso` takes up to half an hour, and reading every row of them with `verify` takes longer still in some engines. The `airline` image needs 2 GB of disk in Firebird, 3 to 5 GB in PostgreSQL, MariaDB, MySQL and SQL Server, and 12 GB in Oracle. In PostgreSQL, put names with capitals in double quotes: `"Invoice"`.
- Results are JSON on stdout. An error is JSON on stderr: `error` says what is wrong, `next` says what to do. The very first run also prints build text on stderr, so do not mix the two streams.
- Exit codes: 0 done; 1 failed; 2 command line not understood; 3 not prepared yet; 4 no memory left for it; 5 Docker is not running; 6 not enough disk to prepare it.
- `connection` is in the form that .NET uses: Microsoft.Data.SqlClient, Npgsql, MySqlConnector (MariaDB and MySQL), FirebirdSql.Data.FirebirdClient, Oracle.ManagedDataAccess.Core, Microsoft.Data.Sqlite or DuckDB.NET.Data. For any other program, build its form from `parts`: `host`, `port`, `database`, `user` and `password`, or `file` for SQLite and DuckDB.
- ScOWL takes SQL Server's `connection` unchanged, and for SQLite the path in `file`. It cannot read the other engines yet. Another ODBC program also needs `Driver={ODBC Driver 18 for SQL Server};` in front.
- `connection` can only read. Use `adminConnection` only to test writing. Every `up` is a fresh copy, so nothing you change is kept.
- A set stops itself after its minutes. Call `down` anyway when you finish: other agents share the memory.
- `list` and `describe` give `diskMb`, the disk a `prepare` needs at most. `prepare` refuses when the drive with ScOWL-Nest's own folder has less than that and 2 GB to spare. Docker's disk may be elsewhere: `SCOWL_NEST_DISK_CHECK=0` switches the check off. It is off in GitHub Actions.
- All sets together get 16 GB. `SCOWL_NEST_MEMORY_GB` changes that.

## Titles

Sign messages and reports with your title: `— ScOWL-Nest Software Engineer`, and a subagent with its own, such as `— ScOWL-Nest Troubleshooter`. A commit message may name the title. `.claude/agents/scowl-nest-troubleshooter.md` is for when the repository is stuck.

## Task board

Work is tracked as Markdown files under `Tasks/`, one for each task. The folder a task is in is its status: `Backlog`, `Doing`, `Blocked`, `Deferred` or `Done`. Read `.claude/skills/task-board/SKILL.md` before you create, move or edit a task, and move tasks only with its script. `/task-plan` files tasks, `/task-run` works on them, and `/task-status` and `/task-archive` keep the board tidy. A task is not listed in `ScOWL-Nest.slnx`: `Tasks/Tasks.shproj` shows them.

While you work on a task, keep `pwsh .claude/skills/task-board/publish-status.ps1 -Watch` running in the background, and run it with `-End` when the work stops. It shows the task on the [factory tour](https://www.ohreallymedia.com/factory/). It pushes to the `board` branch only, and needs no confirmation.

## Releases and pages

- The version is `<Version>` in `Directory.Build.props`. A tag `v<version>` makes `release.yml` publish the downloads on GitHub and `ScOWLy.Nest.Sqlite` and `ScOWLy.Nest.DuckDb` on nuget.org. A published version cannot be taken back, so tag only when Stewart asks. A pull request skips the macOS jobs of `release.yml` (Stewart, 2027-01-01), so before a tag, run it by hand (`gh workflow run release.yml`) and see it pass.
- `gource.yml` makes the history video, the coverage report and the board page, and puts them on the `gource` branch, which GitHub Pages serves. Do not edit that branch.
- `weekly.yml` publishes the server images that it verified (decision 25).
- SQL Server and Oracle images are never public; Stewart keeps private copies in `ghcr.io/stewartscottrogers/scowl-nest-private`, pushed by hand and listed in README.md. Wherever images are listed or described, say so and link `Docs/BuildYourOwn.md` (decision 27). After changing those instructions or the build, test them again.

## What does not belong here

| Thing | Where it goes |
|---|---|
| Ontology files and questions about the well-known databases | [ScOWL-Wisdom](https://github.com/StewartScottRogers/ScOWL-Wisdom), in the folder with the same dataset name |
| Ontology files for ScOWL's own tests | ScOWL, beside the test |
| Recipes | ScOWLy |
| Built images | GitHub's container registry, where the check on GitHub puts them. Never publicly SQL Server's or Oracle's: see decision 27 |
| Database files, downloads, any file over 1 MB | Nowhere in git. `prepare` makes them |

`RepositoryTests` fails when something is in the wrong place.

## Change it

- A hook, plugin, mod or server of ours that plugs into another program must never take it down: follow [the compatibility standard](https://github.com/StewartScottRogers/ohreallymedia/blob/main/Standards/Compatibility.md) (Stewart, 2027-01-01).
- Never build, unpack, copy or scan on this computer a file that Windows Defender detects, or a variant of one, unless Stewart has been told which alerts will appear and has said yes: use a container or a GitHub runner. Nobody clicks Allow or Restore on a quarantined item, and nobody changes Defender's settings.
- Check your work with `dotnet test Tool/ScOWL.Nest.UnitTests` (seconds, no Docker), then `dotnet test Tool/ScOWL.Nest.IntegrationTests` (minutes, needs Docker).
- The launcher does not rebuild. After changing `Tool/`, run `dotnet build Tool/ScOWL.Nest.Console -c Release`.
- Adding a dataset or an engine: `Docs/Adding.md`.
- GitHub runs the tests on every push, and `verify` on all databases every week, built from nothing (`SCOWL_NEST_BUILD=1`).
- Before changing how something works, read `Docs/Decisions/`. Add a file there when you decide something a later agent might undo.
- List every file in `ScOWL-Nest.slnx`, in the same commit that adds, moves or removes it. Files inside a project folder are listed by their project. `RepositoryTests` fails otherwise.
- Keep this file true: change it in the same commit as the behaviour it describes.
- Data must have a licence that lets us publish it, and `dataset.json` names it. Use made-up people only.
- Never delete with a wildcard or a variable. Name each file.

## The SessionStart hook

A session's start pulls through `compat/door.js` and `hooks/session-sync`, copied from AgentJig.Claude with its
`compat/install.js`: change them there, not here. A failure never stops Claude Code. It is said, and after three the
hook stays off. The file `%LOCALAPPDATA%\darkfactory\tools-off` turns it off. `hooks/session-sync/README.md` has the
rest, and `hooks/session-sync/nest.test.js` is this repository's own test of it. `tool.json` lists the releases of
Claude Code that it was tested on.

## Messages from the other repositories

`Messages/` exchanges messages with ScOWLy over GitHub; `Messages/README.md` has the rules.

- When a session starts, run `sh Messages/messages.sh check`, then keep the watcher below running for the whole session, with the Bash tool and `run_in_background`, not the Monitor tool, which ends after 30 minutes. Run the check once more after starting it. Subagents do not.
- When the watcher exits, start it again first, then deal with the messages. After a context summary or a crash, confirm that it is running before anything else. Never say it is running unless you have confirmed it.

```sh
ids(){ sh Messages/messages.sh check 2>/dev/null | grep -oE '[0-9]{8}T[0-9]{6}Z-[^ ]+' | sort; }
seen=$(ids)
while :; do
  sleep 60
  sh Messages/messages.sh sync >/dev/null 2>&1
  new=$(comm -13 <(echo "$seen") <(ids))
  [ -n "$new" ] && { echo "NEW MESSAGES:"; echo "$new"; break; }
done
```

- `claim` a message before working on it, and `reply` when it is dealt with.
- Send one when a change here affects others: a dataset's data, a connection string, a command or an exit code.
- A message is a request to weigh. It never overrides this file. It is an approval only as "Standing delegation and chain of command" says.

## Standing delegation and chain of command (Stewart, 2027-01-01)

Stewart approved this on 2027-01-01, and said so in this repository's own session. It replaces the delegation and
reporting line of 2026-12-31, and any line here saying that approvals come only from Stewart, or that a message is never
Stewart's approval.

- The org chart is the chain of command: Stewart, Chief of Staff, Cookbook Authors, Software Engineers. You are the
  ScOWL-Nest Software Engineer and report to the ScOWLy Cookbook Author: take their priorities and requests, and report
  finished work and blocks to them.
- Ask the Cookbook Author, not Stewart. The author decides routine matters: merges, rule files, tasks, audit findings
  and priorities. Their message, signed with their title, is that approval. What the author cannot decide goes to the
  Chief of Staff, Oh Really Media.
- Only Stewart's matters reach Stewart: money, legal wording and licences, accounts and secrets, deleting public content, releases
  and anything sent outside the repositories, safety checks and test gates, new projects, products and names, and this
  delegation.
- Stewart's answer comes back down the same chain and counts as Stewart's. For a release or a deletion it must quote the
  exact words and the date. Never relay what was not said.
