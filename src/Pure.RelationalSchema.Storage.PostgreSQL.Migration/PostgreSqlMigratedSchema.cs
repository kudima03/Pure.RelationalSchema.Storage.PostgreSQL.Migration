using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.Migration.Abstractions.SchemaMigration;
using Pure.RelationalSchema.Migration.Abstractions.TableMapping;
using Pure.RelationalSchema.Storage.PostgreSQL.Creation;
using IDbConnection = System.Data.IDbConnection;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Migration;

public sealed record PostgreSqlMigratedSchema : ISchema
{
    private readonly ISchema _schema;

    public PostgreSqlMigratedSchema(
        ISchema source,
        ISchema target,
        IDbConnection connection
    )
        : this(new SchemaMigration(source, target), connection)
    { }

    public PostgreSqlMigratedSchema(
        ISchema source,
        ISchema target,
        IEnumerable<ITableMapping> tables,
        IDbConnection connection
    )
        : this(new SchemaMigration(source, target, tables), connection)
    { }

    public PostgreSqlMigratedSchema(ISchemaMigration migration, IDbConnection connection)
        : this(
            new PostgreSqlCreatedSchema(
                new PostgreSqlReshapedSchema(migration, connection),
                connection
            )
        )
    { }

    private PostgreSqlMigratedSchema(ISchema schema)
    {
        _schema = schema;
    }

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public IString Name => _schema.Name;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public IEnumerable<ITable> Tables => _schema.Tables;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public IEnumerable<IForeignKey> ForeignKeys => _schema.ForeignKeys;

    public bool Equals(PostgreSqlMigratedSchema? other)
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
