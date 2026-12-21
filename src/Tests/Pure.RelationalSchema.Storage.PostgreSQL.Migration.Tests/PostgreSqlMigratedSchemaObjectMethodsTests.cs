using System.Diagnostics;
using System.Reflection;
using System.Text;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.ColumnType;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Migration.Tests;

using Column = Column.Column;
using Schema = Schema.Schema;
using Table = Table.Table;

public sealed record PostgreSqlMigratedSchemaObjectMethodsTests
    : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public PostgreSqlMigratedSchemaObjectMethodsTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void ThrowsOnToStringWithoutMigrating()
    {
        ISchema source = Stored("MigratedToStringSource");
        ISchema target = Renamed(source, "MigratedToStringTarget");

        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlMigratedSchema(source, target, _fixture.Connection).ToString()
        );
        Assert.True(_fixture.SchemaExists(source));
        Assert.False(_fixture.SchemaExists(target));
    }

    [Fact]
    public void ThrowsOnGetHashCodeWithoutMigrating()
    {
        ISchema source = Stored("MigratedHashCodeSource");
        ISchema target = Renamed(source, "MigratedHashCodeTarget");

        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlMigratedSchema(
                source,
                target,
                _fixture.Connection
            ).GetHashCode()
        );
        Assert.True(_fixture.SchemaExists(source));
        Assert.False(_fixture.SchemaExists(target));
    }

    [Fact]
    public void ThrowsOnEqualsWithoutMigrating()
    {
        ISchema source = Stored("MigratedEqualsSource");
        ISchema target = Renamed(source, "MigratedEqualsTarget");

        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlMigratedSchema(source, target, _fixture.Connection).Equals(
                new PostgreSqlMigratedSchema(source, target, _fixture.Connection)
            )
        );
        Assert.True(_fixture.SchemaExists(source));
        Assert.False(_fixture.SchemaExists(target));
    }

    [Fact]
    public void ThrowsOnEqualsWithItself()
    {
        ISchema source = Stored("MigratedEqualsItselfSource");
        ISchema target = Renamed(source, "MigratedEqualsItselfTarget");
        PostgreSqlMigratedSchema migrated = new PostgreSqlMigratedSchema(
            source,
            target,
            _fixture.Connection
        );

        _ = Assert.Throws<NotSupportedException>(() => migrated.Equals(migrated));
        Assert.True(_fixture.SchemaExists(source));
    }

    [Fact]
    public void ThrowsOnEqualsWithNull()
    {
        ISchema source = Stored("MigratedEqualsNullSource");
        ISchema target = Renamed(source, "MigratedEqualsNullTarget");

        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlMigratedSchema(source, target, _fixture.Connection).Equals(null)
        );
        Assert.True(_fixture.SchemaExists(source));
    }

    [Fact]
    public void ThrowsOnEqualsWithAnotherType()
    {
        ISchema source = Stored("MigratedEqualsObjectSource");
        ISchema target = Renamed(source, "MigratedEqualsObjectTarget");

        _ = Assert.Throws<NotSupportedException>(() =>
            new PostgreSqlMigratedSchema(source, target, _fixture.Connection).Equals(
                new object()
            )
        );
        Assert.True(_fixture.SchemaExists(source));
    }

    [Fact]
    public void ThrowsOnPrintMembersWithoutMigrating()
    {
        ISchema source = Stored("MigratedPrintMembersSource");
        ISchema target = Renamed(source, "MigratedPrintMembersTarget");
        MethodInfo printMembers = typeof(PostgreSqlMigratedSchema).GetMethod(
            "PrintMembers",
            BindingFlags.Instance | BindingFlags.NonPublic
        )!;

        TargetInvocationException exception = Assert.Throws<TargetInvocationException>(
            () =>
                printMembers.Invoke(
                    new PostgreSqlMigratedSchema(source, target, _fixture.Connection),
                    [new StringBuilder()]
                )
        );
        _ = Assert.IsType<NotSupportedException>(exception.InnerException);
        Assert.True(_fixture.SchemaExists(source));
        Assert.False(_fixture.SchemaExists(target));
    }

    [Theory]
    [InlineData(nameof(PostgreSqlMigratedSchema.Name))]
    [InlineData(nameof(PostgreSqlMigratedSchema.Tables))]
    [InlineData(nameof(PostgreSqlMigratedSchema.ForeignKeys))]
    public void HidesPropertyFromDebugger(string property)
    {
        Assert.Equal(
            DebuggerBrowsableState.Never,
            typeof(PostgreSqlMigratedSchema)
                .GetProperty(property)!
                .GetCustomAttribute<DebuggerBrowsableAttribute>()!
                .State
        );
    }

    private static ISchema Renamed(ISchema schema, string name)
    {
        return new Schema(new String(name), schema.Tables, schema.ForeignKeys);
    }

    private ISchema Stored(string name)
    {
        ITable table = new Table(
            new String("Items"),
            [new Column(new String("Id"), new IntColumnType())],
            []
        );
        ISchema schema = new Schema(new String(name), [table], []);
        _fixture.Store(schema);
        return schema;
    }
}
