using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Migration.Abstractions.ColumnMapping;

namespace Pure.RelationalSchema.Storage.PostgreSQL.Migration;

public sealed record ColumnMapping : IColumnMapping
{
    public ColumnMapping(IColumn source, IColumn target)
    {
        Source = source;
        Target = target;
    }

    public IColumn Source { get; }

    public IColumn Target { get; }

    public bool Equals(ColumnMapping? other)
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
}
