using System.Data.Common;
using Npgsql;

namespace ScOWL.Nest;

/// <summary>PostgreSQL in a container.</summary>
/// <param name="repository">Where the Dockerfile is.</param>
/// <param name="storage">Where downloads go.</param>
/// <param name="description">What engine.json says.</param>
public class PostgresEngine(NestRepository repository, NestStorage storage, EngineDescription description) : ContainerEngine(repository, storage, description)
{
    /// <inheritdoc/>
    public override string Name => "postgres";

    /// <inheritdoc/>
    protected override SqlDialect Dialect => SqlDialect.Postgres;

    /// <inheritdoc/>
    protected override int Port => 5432;

    /// <inheritdoc/>
    protected override IReadOnlyList<string> ServerCommand => ["postgres"];

    /// <inheritdoc/>
    protected override string WriteLoadScript(Dataset dataset, IEnumerable<string> statements)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        string database = Dialect.QuoteTable(dataset.DatabaseName);

        // A dump drops and makes its own database, so there has to be one to drop.
        IEnumerable<string> data = dataset.Description.Backup is null
            ? [$"\\connect {database}\n", "BEGIN;\n", .. statements.Select(statement => $"{statement};\n"), "COMMIT;\n"]
            : ["\\i /nest/data.bak\n", $"\\connect {database}\n"];
        return string.Concat(
        [
            $"CREATE DATABASE {database};\n",
            .. data,
            $"CREATE ROLE reader LOGIN PASSWORD '{ReaderPassword}';\n",
            "GRANT pg_read_all_data TO reader;\n",
            "ALTER ROLE reader SET default_transaction_read_only = on;\n",
            "VACUUM ANALYZE;\n",
        ]);
    }

    /// <inheritdoc/>
    protected override string WriteCopy(DatasetTable table, string file)
    {
        ArgumentNullException.ThrowIfNull(table);

        // In PostgreSQL's CSV an empty field is a missing value and "" is an empty text, which is how the file is written.
        return $"COPY {QuoteTable(table.Name)} FROM '{file}' WITH (FORMAT csv)";
    }

    /// <inheritdoc/>
    protected override RunningDatabase Connect(Dataset dataset, string container, string port)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        string server = $"Host=127.0.0.1;Port={port};Database={dataset.DatabaseName}";
        return new RunningDatabase(
            $"{Name}/{dataset.Name}",
            container,
            $"{server};Username=reader;Password={ReaderPassword}",
            $"{server};Username=postgres;Password={AdminPassword}",
            ListParts(dataset, port));
    }

    /// <inheritdoc/>
    protected override IReadOnlyList<string> AskArguments(Dataset dataset, string container, string sql)
    {
        ArgumentNullException.ThrowIfNull(dataset);
        return
        [
            "--env", $"PGPASSWORD={ReaderPassword}", container,
            "psql", "-X", "-A", "-t", "-q", "-v", "ON_ERROR_STOP=1", "-h", "localhost", "-U", "reader", "-d", dataset.DatabaseName, "-c", sql,
        ];
    }

    /// <inheritdoc/>
    public override CatalogQueries Catalog { get; } = new(
        """
        SELECT n.nspname, c.relname, a.attname, format_type(a.atttypid, a.atttypmod), CASE WHEN a.attnotnull THEN 0 ELSE 1 END
        FROM pg_attribute a JOIN pg_class c ON c.oid = a.attrelid JOIN pg_namespace n ON n.oid = c.relnamespace
        WHERE c.relkind IN ('r', 'p', 'v') AND a.attnum > 0 AND NOT a.attisdropped AND n.nspname NOT IN ('pg_catalog', 'information_schema')
        ORDER BY n.nspname, c.relname, a.attnum
        """,
        """
        SELECT n.nspname, c.relname, a.attname
        FROM pg_constraint k JOIN pg_class c ON c.oid = k.conrelid JOIN pg_namespace n ON n.oid = c.relnamespace
        CROSS JOIN LATERAL unnest(k.conkey) WITH ORDINALITY AS u(num, place)
        JOIN pg_attribute a ON a.attrelid = k.conrelid AND a.attnum = u.num
        WHERE k.contype = 'p' AND n.nspname NOT IN ('pg_catalog', 'information_schema') ORDER BY n.nspname, c.relname, u.place
        """,
        """
        SELECT n.nspname, c.relname, k.conname, a.attname, rn.nspname, r.relname, ra.attname
        FROM pg_constraint k JOIN pg_class c ON c.oid = k.conrelid JOIN pg_namespace n ON n.oid = c.relnamespace
        JOIN pg_class r ON r.oid = k.confrelid JOIN pg_namespace rn ON rn.oid = r.relnamespace
        CROSS JOIN LATERAL unnest(k.conkey, k.confkey) WITH ORDINALITY AS u(num, other, place)
        JOIN pg_attribute a ON a.attrelid = k.conrelid AND a.attnum = u.num
        JOIN pg_attribute ra ON ra.attrelid = k.confrelid AND ra.attnum = u.other
        WHERE k.contype = 'f' ORDER BY n.nspname, c.relname, k.conname, u.place
        """);

    /// <inheritdoc/>
    public override string CatalogType(string type) => CatalogTypes.Fill(new Dictionary<string, string> { ["int"] = "integer", ["bigint"] = "bigint", ["moment"] = "timestamp(6) without time zone", ["bool"] = "boolean", ["date"] = "date", ["datetime"] = "timestamp(0) without time zone", ["text"] = "character varying{0}", ["decimal"] = "numeric{0}" }, type);

    /// <inheritdoc/>
    public override DbConnection CreateConnection(string connectionString) => new NpgsqlConnection(connectionString);
}
