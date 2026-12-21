using System.Data;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Bool;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.Migration.Abstractions.SchemaMigration;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Migration;

internal sealed record PostgreSqlReshapedSchema : ISchema
{
    private readonly ISchemaMigration _migration;

    private readonly Lazy<IBool> _migrated;

    public PostgreSqlReshapedSchema(ISchemaMigration migration, IDbConnection connection)
    {
        _migration = migration;
        _migrated = new Lazy<IBool>(() =>
        {
            using IDbCommand command = connection.CreateCommand();
            IString migrationScript = new SchemaMigrationStatement(
                migration.Source,
                migration.Target,
                new CompleteTableMappings(
                    migration.Source,
                    migration.Target,
                    migration.Tables
                )
            );
            command.CommandText = migrationScript.TextValue;
            _ = command.ExecuteNonQuery();
            return new True();
        });
    }

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public IString Name =>
        _migrated.Value.BoolValue
            ? _migration.Target.Name
            : throw new ArgumentException();

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public IEnumerable<ITable> Tables =>
        _migrated.Value.BoolValue
            ? _migration.Target.Tables
            : throw new ArgumentException();

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public IEnumerable<IForeignKey> ForeignKeys =>
        _migrated.Value.BoolValue
            ? _migration.Target.ForeignKeys
            : throw new ArgumentException();

    public bool Equals(PostgreSqlReshapedSchema? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }

    [SuppressMessage(
        "CodeQuality",
        "IDE0051",
        Justification = "Replaces the generated PrintMembers, which reads the properties"
            + " and so would run the migration."
    )]
    private bool PrintMembers(StringBuilder builder)
    {
        throw new NotSupportedException();
    }
}
