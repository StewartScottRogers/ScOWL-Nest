namespace ScOWL.Nest;

/// <summary>What a column of a backup dataset becomes in an engine that cannot load the backup.</summary>
public static class PortableTypes
{
    /// <summary>Gives our own type for a type of SQL Server or PostgreSQL.</summary>
    /// <param name="type">The type as tables.json of a backup dataset writes it.</param>
    /// <returns>int, bigint, bool, date, moment (a date and time with a fraction of a second), decimal(p,s), text(n), or text for a text of any length.</returns>
    public static string Of(string type)
    {
        ArgumentNullException.ThrowIfNull(type);
        int bracket = type.IndexOf('(', StringComparison.Ordinal);
        string name = bracket < 0 ? type : type[..bracket];
        string size = bracket < 0 ? string.Empty : type[bracket..];
        return name switch
        {
            "int" or "smallint" or "tinyint" or "integer" => "int",
            "bigint" => "bigint",
            "bit" or "boolean" => "bool",
            "date" => "date",
            "datetime" or "datetime2" or "smalldatetime" or "timestamp with time zone" or "timestamp without time zone" => "moment",
            "decimal" or "numeric" when size.Length > 0 => $"decimal{size}",
            "money" => "decimal(19,4)",
            "smallmoney" => "decimal(10,4)",
            "uniqueidentifier" => "text(36)",
            "nvarchar" or "nchar" or "varchar" or "character" when size.Length > 0 && size != "(max)" => $"text{size}",

            // What the other engines have no type for stays the text that the export wrote.
            "nvarchar" or "varchar" or "character" or "text" or "xml" or "jsonb" or "geography" or "hierarchyid" or "varbinary"
                or "point" or "tstzrange" or "integer[]" or "time" or "time without time zone" or "interval" => "text",
            _ => throw new NestException(NestExitCode.Failed, $"There is no rule for the column type {type}.", "Add it to PortableTypes."),
        };
    }
}
