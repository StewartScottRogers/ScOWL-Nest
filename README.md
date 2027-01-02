# ScOWL-Nest

Loaded, throwaway test databases for AI programming agents. An agent starts any mix of them in seconds, several agents can do so at once, and every copy cleans itself up.

It is part of the [ScOWL](https://github.com/StewartScottRogers/ScOWL) family. [ScOWL-Wisdom](https://github.com/StewartScottRogers/ScOWL-Wisdom) says what the well-known databases here mean.

```sh
./scowl-nest list
./scowl-nest prepare postgres/chinook sqlserver/gaps sqlite/names    # once per computer
./scowl-nest up postgres/chinook sqlserver/gaps sqlite/names         # prints an ID and connection strings
./scowl-nest down <id>
```

| Dataset | What it is | Engines |
|---|---|---|
| `gaps` | Our own: missing values | all |
| `names` | Our own: names that are hard to quote | all |
| `chinook` | A music store, 11 tables | all |
| `adventureworks` | Microsoft's bicycle maker, 71 tables | SQL Server, PostgreSQL, MariaDB, MySQL, Firebird, Oracle, SQLite, DuckDB |
| `wideworldimporters` | Microsoft's wholesaler, 48 tables | SQL Server, PostgreSQL, MariaDB, MySQL, Firebird, Oracle, SQLite, DuckDB |
| `sakila` | A DVD rental shop, 15 tables | all |
| `northwind` | Microsoft's small trading company, 13 tables | all |
| `contoso` | A retailer, about half a million rows, 8 tables | all |
| `airline` | Flight bookings, about 11 million rows, 9 tables and 3 views | PostgreSQL, SQL Server, MariaDB, MySQL, Firebird, Oracle, SQLite, DuckDB |

You need the .NET 10 SDK, and Docker for the server databases. The engines are SQL Server, PostgreSQL, MariaDB, MySQL, Firebird, Oracle Database Free, SQLite and DuckDB. In the table below, "all" means every engine; In Oracle, `gaps` and `names` differ a little: see below. SQLite and DuckDB are files and need no Docker.

Oracle cannot store an empty text or put a double quote in a name. So in `oracle/gaps` the one empty subtitle is NULL, and in `oracle/names` the column `Say "What"]` is called `Say 'What']`. `scowl-nest describe` says so, and gives Oracle's own known answers.

`adventureworks`, `wideworldimporters` and `airline` also differ outside their own engine: special types such as geography, XML and JSON are text there, and a moment keeps at most 6 digits of a second. `scowl-nest describe` says how. Their rows come from the [data-1](https://github.com/StewartScottRogers/ScOWL-Nest/releases/tag/data-1) release, and those of `airline`, with its three views as tables, from [data-2](https://github.com/StewartScottRogers/ScOWL-Nest/releases/tag/data-2).

**[AGENTS.md](AGENTS.md) has every command and rule**, for people as well as agents. [Docs/Adding.md](Docs/Adding.md) says how to add a dataset or an engine.

<p align="center">
<a href="https://stewartscottrogers.github.io/ScOWL-Nest/"><img src="https://github.com/StewartScottRogers/ScOWL-Nest/raw/gource/gource.gif" alt="Gource animation of ScOWL-Nest's commit history - click to watch in 4K" width="800"></a>
</p>

### [▶ Watch the history in 4K](https://stewartscottrogers.github.io/ScOWL-Nest/)

### [▦ Live task board](https://stewartscottrogers.github.io/ScOWL-Nest/board/)

What is planned, in progress and done, with charts of tasks completed, NuGet packages shipped and Docker images released. The [live task board](https://stewartscottrogers.github.io/ScOWL-Nest/board/) reads the files in [`Tasks/`](Tasks/README.md) and the open pull requests, and refreshes itself.

### Code coverage

[![Code coverage](https://github.com/StewartScottRogers/ScOWL-Nest/raw/gource/coverage/badge.svg)](https://stewartscottrogers.github.io/ScOWL-Nest/coverage/)

[Downloads](https://github.com/StewartScottRogers/ScOWL-Nest/releases) · [Image package](https://github.com/StewartScottRogers/ScOWL-Nest/pkgs/container/scowl-nest)

## Docker images

`prepare` makes these on your computer. A running container is named `scowl-nest-<engine>-<dataset>-<id>-<number>`.

SQL Server and Oracle cannot be pulled: [build your own](Docs/BuildYourOwn.md).

| Image | Server | What it holds | Tables | Rows | Published |
|---|---|---|---|---|---|
| `scowl-nest/testdb-postgres-gaps` | PostgreSQL 18 | Our own: missing values | 3 | 9 | yes |
| `scowl-nest/testdb-postgres-names` | PostgreSQL 18 | Our own: names that are hard to quote | 3 | 10 | yes |
| `scowl-nest/testdb-postgres-chinook` | PostgreSQL 18 | A music store | 11 | 15,607 | yes |
| `scowl-nest/testdb-postgres-northwind` | PostgreSQL 18 | Microsoft's small trading company | 13 | 3,308 | yes |
| `scowl-nest/testdb-postgres-sakila` | PostgreSQL 18 | A DVD rental shop | 15 | 46,273 | yes |
| `scowl-nest/testdb-postgres-contoso` | PostgreSQL 18 | An electronics retailer | 8 | 685,435 | yes |
| `scowl-nest/testdb-postgres-adventureworks` | PostgreSQL 18 | Microsoft's bicycle maker | 71 | 760,837 | yes |
| `scowl-nest/testdb-postgres-wideworldimporters` | PostgreSQL 18 | Microsoft's wholesaler | 48 | 4,713,833 | yes |
| `scowl-nest/testdb-postgres-airline` | PostgreSQL 18 | Flight bookings | 12 | 10,729,352 | yes |
| `scowl-nest/testdb-sqlserver-gaps` | SQL Server 2022 | Our own: missing values | 3 | 9 | no |
| `scowl-nest/testdb-sqlserver-names` | SQL Server 2022 | Our own: names that are hard to quote | 3 | 10 | no |
| `scowl-nest/testdb-sqlserver-chinook` | SQL Server 2022 | A music store | 11 | 15,607 | no |
| `scowl-nest/testdb-sqlserver-northwind` | SQL Server 2022 | Microsoft's small trading company | 13 | 3,308 | no |
| `scowl-nest/testdb-sqlserver-sakila` | SQL Server 2022 | A DVD rental shop | 15 | 46,273 | no |
| `scowl-nest/testdb-sqlserver-contoso` | SQL Server 2022 | An electronics retailer | 8 | 685,435 | no |
| `scowl-nest/testdb-sqlserver-airline` | SQL Server 2022 | Flight bookings | 12 | 10,729,352 | no |
| `scowl-nest/testdb-sqlserver-adventureworks` | SQL Server 2022 | Microsoft's bicycle maker | 71 | 760,837 | no |
| `scowl-nest/testdb-sqlserver-wideworldimporters` | SQL Server 2022 | Microsoft's wholesaler | 48 | 4,713,833 | no |
| `scowl-nest/testdb-mariadb-gaps` | MariaDB 12.3 | Our own: missing values | 3 | 9 | yes |
| `scowl-nest/testdb-mariadb-names` | MariaDB 12.3 | Our own: names that are hard to quote | 3 | 10 | yes |
| `scowl-nest/testdb-mariadb-adventureworks` | MariaDB 12.3 | Microsoft's bicycle maker | 71 | 760,837 | yes |
| `scowl-nest/testdb-mariadb-wideworldimporters` | MariaDB 12.3 | Microsoft's wholesaler | 48 | 4,713,833 | yes |
| `scowl-nest/testdb-mariadb-airline` | MariaDB 12.3 | Flight bookings | 12 | 10,729,352 | yes |
| `scowl-nest/testdb-mariadb-chinook` | MariaDB 12.3 | A music store | 11 | 15,607 | yes |
| `scowl-nest/testdb-mariadb-northwind` | MariaDB 12.3 | Microsoft's small trading company | 13 | 3,308 | yes |
| `scowl-nest/testdb-mariadb-sakila` | MariaDB 12.3 | A DVD rental shop | 15 | 46,273 | yes |
| `scowl-nest/testdb-mariadb-contoso` | MariaDB 12.3 | An electronics retailer | 8 | 685,435 | yes |
| `scowl-nest/testdb-mysql-gaps` | MySQL 8.4 | Our own: missing values | 3 | 9 | yes |
| `scowl-nest/testdb-mysql-names` | MySQL 8.4 | Our own: names that are hard to quote | 3 | 10 | yes |
| `scowl-nest/testdb-mysql-adventureworks` | MySQL 8.4 | Microsoft's bicycle maker | 71 | 760,837 | yes |
| `scowl-nest/testdb-mysql-wideworldimporters` | MySQL 8.4 | Microsoft's wholesaler | 48 | 4,713,833 | yes |
| `scowl-nest/testdb-mysql-airline` | MySQL 8.4 | Flight bookings | 12 | 10,729,352 | yes |
| `scowl-nest/testdb-mysql-chinook` | MySQL 8.4 | A music store | 11 | 15,607 | yes |
| `scowl-nest/testdb-mysql-northwind` | MySQL 8.4 | Microsoft's small trading company | 13 | 3,308 | yes |
| `scowl-nest/testdb-mysql-sakila` | MySQL 8.4 | A DVD rental shop | 15 | 46,273 | yes |
| `scowl-nest/testdb-mysql-contoso` | MySQL 8.4 | An electronics retailer | 8 | 685,435 | yes |
| `scowl-nest/testdb-firebird-gaps` | Firebird 5 | Our own: missing values | 3 | 9 | yes |
| `scowl-nest/testdb-firebird-names` | Firebird 5 | Our own: names that are hard to quote | 3 | 10 | yes |
| `scowl-nest/testdb-firebird-adventureworks` | Firebird 5 | Microsoft's bicycle maker | 71 | 760,837 | yes |
| `scowl-nest/testdb-firebird-wideworldimporters` | Firebird 5 | Microsoft's wholesaler | 48 | 4,713,833 | yes |
| `scowl-nest/testdb-firebird-airline` | Firebird 5 | Flight bookings | 12 | 10,729,352 | yes |
| `scowl-nest/testdb-firebird-chinook` | Firebird 5 | A music store | 11 | 15,607 | yes |
| `scowl-nest/testdb-firebird-northwind` | Firebird 5 | Microsoft's small trading company | 13 | 3,308 | yes |
| `scowl-nest/testdb-firebird-sakila` | Firebird 5 | A DVD rental shop | 15 | 46,273 | yes |
| `scowl-nest/testdb-firebird-contoso` | Firebird 5 | An electronics retailer | 8 | 685,435 | yes |
| `scowl-nest/testdb-oracle-gaps` | Oracle Database Free 26ai | Our own: missing values | 3 | 9 | no |
| `scowl-nest/testdb-oracle-names` | Oracle Database Free 26ai | Our own: names that are hard to quote | 3 | 10 | no |
| `scowl-nest/testdb-oracle-chinook` | Oracle Database Free 26ai | A music store | 11 | 15,607 | no |
| `scowl-nest/testdb-oracle-northwind` | Oracle Database Free 26ai | Microsoft's small trading company | 13 | 3,308 | no |
| `scowl-nest/testdb-oracle-sakila` | Oracle Database Free 26ai | A DVD rental shop | 15 | 46,273 | no |
| `scowl-nest/testdb-oracle-contoso` | Oracle Database Free 26ai | An electronics retailer | 8 | 685,435 | no |
| `scowl-nest/testdb-oracle-airline` | Oracle Database Free 26ai | Flight bookings | 12 | 10,729,352 | no |
| `scowl-nest/testdb-oracle-adventureworks` | Oracle Database Free 26ai | Microsoft's bicycle maker | 71 | 760,837 | no |
| `scowl-nest/testdb-oracle-wideworldimporters` | Oracle Database Free 26ai | Microsoft's wholesaler | 48 | 4,713,833 | no |

Each image has three tags: a fingerprint of what went into it, the server's version, and `latest`. Its labels (`docker image inspect`) give the engine, version, dataset, tables, rows, licence, build date and git commit. A published image is `ghcr.io/stewartscottrogers/scowl-nest:<engine>-<dataset>-<fingerprint>`. SQLite and DuckDB are files, so they have no images.

The databases are for tests only. Their passwords are public, and they listen on your own computer only. Preparing an Oracle database downloads an image with Oracle Database Free and accepts its [licence terms](https://www.oracle.com/downloads/licenses/oracle-free-license.html). Preparing a SQL Server database downloads Microsoft's image and accepts its [licence terms](https://go.microsoft.com/fwlink/?linkid=857698) for the free Developer edition.

The code and our own datasets have the [MIT licence](LICENSE.txt). Each `dataset.json` names the licence of its data.

### Image URLs

Pull any of these with `docker pull <URL>`; no sign-in is needed. **SQL Server and Oracle images are not public.** The project's owner keeps private copies, listed below; everyone else builds their own with [the tested instructions](Docs/BuildYourOwn.md), which an AI agent can follow. The end of each tag changes when the data or the build changes; `scowl-nest prepare` always finds the right one.

```
ghcr.io/stewartscottrogers/scowl-nest:postgres-airline-041c4f16d9b6
ghcr.io/stewartscottrogers/scowl-nest:postgres-chinook-7948d9a64b4c
ghcr.io/stewartscottrogers/scowl-nest:postgres-contoso-29110457efcc
ghcr.io/stewartscottrogers/scowl-nest:postgres-gaps-2a624736ed00
ghcr.io/stewartscottrogers/scowl-nest:postgres-names-9abb6c396872
ghcr.io/stewartscottrogers/scowl-nest:postgres-northwind-26d430efbc35
ghcr.io/stewartscottrogers/scowl-nest:postgres-sakila-12157cee7a08
ghcr.io/stewartscottrogers/scowl-nest:postgres-adventureworks-b35df9852bc7
ghcr.io/stewartscottrogers/scowl-nest:postgres-wideworldimporters-84c5365e1879
ghcr.io/stewartscottrogers/scowl-nest:mariadb-chinook-dcad1cccaebe
ghcr.io/stewartscottrogers/scowl-nest:mariadb-contoso-3a144bebdf30
ghcr.io/stewartscottrogers/scowl-nest:mariadb-gaps-936dd9189e8f
ghcr.io/stewartscottrogers/scowl-nest:mariadb-names-50e2243b1d47
ghcr.io/stewartscottrogers/scowl-nest:mariadb-northwind-08a51d57070c
ghcr.io/stewartscottrogers/scowl-nest:mariadb-sakila-f1fd250388b8
ghcr.io/stewartscottrogers/scowl-nest:mariadb-adventureworks-ec3a3bb95b86
ghcr.io/stewartscottrogers/scowl-nest:mariadb-airline-e87c94646bdf
ghcr.io/stewartscottrogers/scowl-nest:mariadb-wideworldimporters-e9770839c50e
ghcr.io/stewartscottrogers/scowl-nest:mysql-chinook-86388aaf4374
ghcr.io/stewartscottrogers/scowl-nest:mysql-contoso-10dee8bd3f67
ghcr.io/stewartscottrogers/scowl-nest:mysql-gaps-a0324a2d7d1b
ghcr.io/stewartscottrogers/scowl-nest:mysql-names-a344c73ad76a
ghcr.io/stewartscottrogers/scowl-nest:mysql-northwind-2dfbbad2679f
ghcr.io/stewartscottrogers/scowl-nest:mysql-sakila-afbcd0fd2aa2
ghcr.io/stewartscottrogers/scowl-nest:mysql-adventureworks-f83b0e9de555
ghcr.io/stewartscottrogers/scowl-nest:mysql-airline-5921794f2ac2
ghcr.io/stewartscottrogers/scowl-nest:mysql-wideworldimporters-7ebdfdbcae6c
ghcr.io/stewartscottrogers/scowl-nest:firebird-chinook-055adff44ca7
ghcr.io/stewartscottrogers/scowl-nest:firebird-contoso-343b27c09111
ghcr.io/stewartscottrogers/scowl-nest:firebird-gaps-2f4c67604ffa
ghcr.io/stewartscottrogers/scowl-nest:firebird-names-c61a9293281a
ghcr.io/stewartscottrogers/scowl-nest:firebird-northwind-8d5cac989bee
ghcr.io/stewartscottrogers/scowl-nest:firebird-sakila-843f0d94388d
ghcr.io/stewartscottrogers/scowl-nest:firebird-adventureworks-2062cd6acecf
ghcr.io/stewartscottrogers/scowl-nest:firebird-airline-27056f9c7309
ghcr.io/stewartscottrogers/scowl-nest:firebird-wideworldimporters-8a29098a9895
```

### Private images: SQL Server and Oracle

**These are private. Only the project's owner can pull them.** For anyone else, including an AI agent, `docker pull` fails: do not try it. **Build your own instead** with [the tested instructions](Docs/BuildYourOwn.md), or the command beside each image.

| Private image (owner only) | Build your own |
|---|---|
| `ghcr.io/stewartscottrogers/scowl-nest-private:sqlserver-gaps-9679f7cb59ae` | `./scowl-nest prepare sqlserver/gaps` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:sqlserver-names-b94c16c0e8ae` | `./scowl-nest prepare sqlserver/names` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:sqlserver-chinook-928255e67b40` | `./scowl-nest prepare sqlserver/chinook` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:sqlserver-northwind-3d599342b5c9` | `./scowl-nest prepare sqlserver/northwind` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:sqlserver-sakila-ae2991315078` | `./scowl-nest prepare sqlserver/sakila` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:sqlserver-contoso-9acd83562ec0` | `./scowl-nest prepare sqlserver/contoso` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:sqlserver-adventureworks-38ae0140009d` | `./scowl-nest prepare sqlserver/adventureworks` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:sqlserver-wideworldimporters-7b19b6322cc4` | `./scowl-nest prepare sqlserver/wideworldimporters` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:sqlserver-airline-ecc7a8be5086` | `./scowl-nest prepare sqlserver/airline` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:oracle-gaps-d67f277b0d2b` | `./scowl-nest prepare oracle/gaps` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:oracle-names-f0b23e44695a` | `./scowl-nest prepare oracle/names` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:oracle-chinook-f404f3c0acba` | `./scowl-nest prepare oracle/chinook` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:oracle-northwind-0445e56e641d` | `./scowl-nest prepare oracle/northwind` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:oracle-sakila-afd3c28aa835` | `./scowl-nest prepare oracle/sakila` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:oracle-contoso-69d9e26a35f7` | `./scowl-nest prepare oracle/contoso` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:oracle-adventureworks-e1c69b3ebc9b` | `./scowl-nest prepare oracle/adventureworks` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:oracle-wideworldimporters-5d6124e007f8` | `./scowl-nest prepare oracle/wideworldimporters` |
| `ghcr.io/stewartscottrogers/scowl-nest-private:oracle-airline-c7ae2fa3ee9b` | `./scowl-nest prepare oracle/airline` |

The owner signs in first: `gh auth token | docker login ghcr.io -u StewartScottRogers --password-stdin`, with the `read:packages` permission.

## SQLite and DuckDB packages

`ScOWLy.Nest.Sqlite` and `ScOWLy.Nest.DuckDb` hold the six database files of each engine. They are copied to `nest-databases/` in your build output. Each also installs its engine for .NET, `Microsoft.Data.Sqlite` or `DuckDB.NET.Data.Full`.

| Package | Runs on |
|---|---|
| `ScOWLy.Nest.Sqlite` | Windows, Linux (also Alpine) and macOS, on x64 and ARM64; .NET and .NET Framework |
| `ScOWLy.Nest.DuckDb` | Windows, Linux (not Alpine) and macOS, on x64 and ARM64; .NET 8 or later |

On .NET Framework, set `<PlatformTarget>x64</PlatformTarget>` (or `x86` or `ARM64`) in your project; without it the SQLite library is not found.

Both are on nuget.org as pre-releases:

```
dotnet add package ScOWLy.Nest.Sqlite --prerelease
dotnet add package ScOWLy.Nest.DuckDb --prerelease
```

[ScOWLy.Nest.Sqlite](https://www.nuget.org/packages/ScOWLy.Nest.Sqlite) · [ScOWLy.Nest.DuckDb](https://www.nuget.org/packages/ScOWLy.Nest.DuckDb)

## Downloads

The [releases page](https://github.com/StewartScottRogers/ScOWL-Nest/releases) has `scowl-nest` for Windows x64, Linux x64 and ARM64, and macOS ARM64. Unpack one and run `scowl-nest` in its folder: it needs no .NET SDK. Server databases still need Docker.

