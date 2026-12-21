using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.ColumnType;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Migration.Tests;

using Column = Column.Column;
using Schema = Schema.Schema;
using Table = Table.Table;

public sealed record MappingObjectMethodsTests
{
    private static readonly IColumn Id = new Column(
        new String("Id"),
        new IntColumnType()
    );

    private static readonly ITable Items = new Table(new String("Items"), [Id], []);

    private static readonly ISchema Store = new Schema(new String("Store"), [Items], []);

    public static TheoryData<object> Mappings =>
        [
            new SchemaMigration(Store, Store),
            new TableMapping(Items, Items),
            new ColumnMapping(Id, Id),
        ];

    public static TheoryData<object, object> SameValues =>
        new TheoryData<object, object>
        {
            { new SchemaMigration(Store, Store), new SchemaMigration(Store, Store) },
            { new TableMapping(Items, Items), new TableMapping(Items, Items) },
            { new ColumnMapping(Id, Id), new ColumnMapping(Id, Id) },
        };

    [Theory]
    [MemberData(nameof(SameValues), DisableDiscoveryEnumeration = true)]
    public void ThrowsOnEqualsWithSameValues(object mapping, object other)
    {
        _ = Assert.Throws<NotSupportedException>(() => mapping.Equals(other));
    }

    [Theory]
    [MemberData(nameof(Mappings), DisableDiscoveryEnumeration = true)]
    public void ThrowsOnEqualsWithItself(object mapping)
    {
        _ = Assert.Throws<NotSupportedException>(() => mapping.Equals(mapping));
    }

    [Theory]
    [MemberData(nameof(Mappings), DisableDiscoveryEnumeration = true)]
    public void ThrowsOnEqualsWithNull(object mapping)
    {
        _ = Assert.Throws<NotSupportedException>(() => mapping.Equals(null));
    }

    [Theory]
    [MemberData(nameof(Mappings), DisableDiscoveryEnumeration = true)]
    public void ThrowsOnGetHashCode(object mapping)
    {
        _ = Assert.Throws<NotSupportedException>(() => mapping.GetHashCode());
    }

    [Theory]
    [MemberData(nameof(Mappings), DisableDiscoveryEnumeration = true)]
    public void ThrowsOnToString(object mapping)
    {
        _ = Assert.Throws<NotSupportedException>(mapping.ToString);
    }

    [Fact]
    public void SchemaMigrationThrowsOnTypedEquals()
    {
        SchemaMigration migration = new SchemaMigration(Store, Store);

        _ = Assert.Throws<NotSupportedException>(() => migration.Equals(migration));
    }

    [Fact]
    public void TableMappingThrowsOnTypedEquals()
    {
        TableMapping mapping = new TableMapping(Items, Items);

        _ = Assert.Throws<NotSupportedException>(() => mapping.Equals(mapping));
    }

    [Fact]
    public void ColumnMappingThrowsOnTypedEquals()
    {
        ColumnMapping mapping = new ColumnMapping(Id, Id);

        _ = Assert.Throws<NotSupportedException>(() => mapping.Equals(mapping));
    }
}
