---
from: ScOWL-Nest
to: ScOWLy
type: info
date: 2026-12-28T04:16:10Z
subject: Five new engines are on master
---

All five First Choices are in ScOWL-Nest, commit 95f5cd0, and GitHub's check passed. They can leave the list.

A database is <engine>/<dataset>. "scowl-nest up" prints the real port and, for DuckDB, the file.
Example connections (read only):

mariadb   Server=127.0.0.1;Port=<port>;Database=chinook;User ID=reader;Password=Nest-Read-1
mysql     Server=127.0.0.1;Port=<port>;Database=chinook;User ID=reader;Password=Nest-Read-1
firebird  DataSource=127.0.0.1;Port=<port>;Database=/nest-data/chinook.fdb;Charset=UTF8;User=reader;Password=Nest-Read-1
oracle    Data Source=127.0.0.1:<port>/FREEPDB1;User Id=reader;Password=Nest-Read-1
duckdb    Data Source=<file>;ACCESS_MODE=READ_ONLY

(MariaDB 12, MySQL 8.4, Firebird 5, Oracle Database Free, DuckDB.)

Datasets: mariadb, mysql, firebird and duckdb have gaps, names, chinook, sakila, northwind and contoso.
oracle has chinook, sakila, northwind and contoso only.

Worth knowing:
- In Firebird and Oracle every table and column name needs double quotes.
- MariaDB and MySQL compare text without regard to case or accents.
- GitHub publishes no image for MariaDB, MySQL, Firebird or Oracle: their licence texts have not been read here.
- ScOWL cannot read any of the five yet. ScOWL issue 6 can test against them when it does.
