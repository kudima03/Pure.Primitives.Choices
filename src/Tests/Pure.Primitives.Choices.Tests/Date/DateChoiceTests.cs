using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Bool;
using Pure.Primitives.Choices.Date;
using Pure.Primitives.Materialized.Date;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Date;

namespace Pure.Primitives.Choices.Tests.Date;

using Date = Primitives.Date.Date;

public sealed record DateChoiceTests
{
    [Fact]
    public void CorrectChooseOnTrueCondition()
    {
        IDate valueOnTrue = new Date(new UShort(3), new UShort(2), new UShort(2001));
        IDate valueOnFalse = new Date(new UShort(12), new UShort(11), new UShort(2010));
        IDate choice = new DateChoice(new True(), valueOnTrue, valueOnFalse);
        Assert.Equal(
            new MaterializedDate(valueOnTrue).Value,
            new MaterializedDate(choice).Value
        );
    }

    [Fact]
    public void CorrectChooseOnFalseCondition()
    {
        IDate valueOnTrue = new Date(new UShort(3), new UShort(2), new UShort(2001));
        IDate valueOnFalse = new Date(new UShort(12), new UShort(11), new UShort(2010));
        IDate choice = new DateChoice(new False(), valueOnTrue, valueOnFalse);
        Assert.Equal(
            new MaterializedDate(valueOnFalse).Value,
            new MaterializedDate(choice).Value
        );
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DateChoice(new True(), new RandomDate(), new RandomDate()).Equals(
                new DateChoice(new True(), new RandomDate(), new RandomDate())
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DateChoice(new True(), new RandomDate(), new RandomDate()).Equals(
                new object()
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DateChoice(new True(), new RandomDate(), new RandomDate()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DateChoice(new True(), new RandomDate(), new RandomDate()).ToString()
        );
    }
}
