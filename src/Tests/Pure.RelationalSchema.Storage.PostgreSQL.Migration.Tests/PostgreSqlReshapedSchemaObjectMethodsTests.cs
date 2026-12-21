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

public sealed record PostgreSqlReshapedSchemaObjectMethodsTests
    : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public PostgreSqlReshapedSchemaObjectMethodsTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void ThrowsOnToStringWithoutReshaping()
    {
        ISchema source = Stored("ReshapedToStringSource");
        ISchema target = Renamed(source, "ReshapedToStringTarget");

        _ = Assert.Throws<NotSupportedException>(() =>
            Reshaped(source, target).ToString()
        );
        Assert.True(_fixture.SchemaExists(source));
        Assert.False(_fixture.SchemaExists(target));
    }

    [Fact]
    public void ThrowsOnGetHashCodeWithoutReshaping()
    {
        ISchema source = Stored("ReshapedHashCodeSource");
        ISchema target = Renamed(source, "ReshapedHashCodeTarget");

        _ = Assert.Throws<NotSupportedException>(() =>
            Reshaped(source, target).GetHashCode()
        );
        Assert.True(_fixture.SchemaExists(source));
        Assert.False(_fixture.SchemaExists(target));
    }

    [Fact]
    public void ThrowsOnEqualsWithoutReshaping()
    {
        ISchema source = Stored("ReshapedEqualsSource");
        ISchema target = Renamed(source, "ReshapedEqualsTarget");

        _ = Assert.Throws<NotSupportedException>(() =>
            Reshaped(source, target).Equals(
                Reshaped(source, target)
            )
        );
        Assert.True(_fixture.SchemaExists(source));
        Assert.False(_fixture.SchemaExists(target));
    }

    [Fact]
    public void ThrowsOnEqualsWithItself()
    {
        ISchema source = Stored("ReshapedEqualsItselfSource");
        ISchema target = Renamed(source, "ReshapedEqualsItselfTarget");
        PostgreSqlReshapedSchema reshaped = Reshaped(source, target);

        _ = Assert.Throws<NotSupportedException>(() => reshaped.Equals(reshaped));
        Assert.True(_fixture.SchemaExists(source));
    }

    [Fact]
    public void ThrowsOnEqualsWithNull()
    {
        ISchema source = Stored("ReshapedEqualsNullSource");
        ISchema target = Renamed(source, "ReshapedEqualsNullTarget");

        _ = Assert.Throws<NotSupportedException>(() =>
            Reshaped(source, target).Equals(null)
        );
        Assert.True(_fixture.SchemaExists(source));
    }

    [Fact]
    public void ThrowsOnEqualsWithAnotherType()
    {
        ISchema source = Stored("ReshapedEqualsObjectSource");
        ISchema target = Renamed(source, "ReshapedEqualsObjectTarget");

        _ = Assert.Throws<NotSupportedException>(() =>
            Reshaped(source, target).Equals(
                new object()
            )
        );
        Assert.True(_fixture.SchemaExists(source));
    }

    [Fact]
    public void ThrowsOnPrintMembersWithoutReshaping()
    {
        ISchema source = Stored("ReshapedPrintMembersSource");
        ISchema target = Renamed(source, "ReshapedPrintMembersTarget");
        MethodInfo printMembers = typeof(PostgreSqlReshapedSchema).GetMethod(
            "PrintMembers",
            BindingFlags.Instance | BindingFlags.NonPublic
        )!;

        TargetInvocationException exception = Assert.Throws<TargetInvocationException>(
            () =>
                printMembers.Invoke(
                    Reshaped(source, target),
                    [new StringBuilder()]
                )
        );
        _ = Assert.IsType<NotSupportedException>(exception.InnerException);
        Assert.True(_fixture.SchemaExists(source));
        Assert.False(_fixture.SchemaExists(target));
    }

    [Theory]
    [InlineData(nameof(PostgreSqlReshapedSchema.Name))]
    [InlineData(nameof(PostgreSqlReshapedSchema.Tables))]
    [InlineData(nameof(PostgreSqlReshapedSchema.ForeignKeys))]
    public void HidesPropertyFromDebugger(string property)
    {
        Assert.Equal(
            DebuggerBrowsableState.Never,
            typeof(PostgreSqlReshapedSchema)
                .GetProperty(property)!
                .GetCustomAttribute<DebuggerBrowsableAttribute>()!
                .State
        );
    }

    private static ISchema Renamed(ISchema schema, string name)
    {
        return new Schema(new String(name), schema.Tables, schema.ForeignKeys);
    }

    private PostgreSqlReshapedSchema Reshaped(ISchema source, ISchema target)
    {
        return new PostgreSqlReshapedSchema(
            new SchemaMigration(source, target),
            _fixture.Connection
        );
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
