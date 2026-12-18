using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Bool;
using Pure.Primitives.Choices.DateTime;
using Pure.Primitives.Materialized.DateTime;
using Pure.Primitives.Number;
using Pure.Primitives.Random.DateTime;

namespace Pure.Primitives.Choices.Tests.DateTime;

using Date = Primitives.Date.Date;
using DateTime = Primitives.DateTime.DateTime;
using Time = Primitives.Time.Time;

public sealed record DateTimeChoiceTests
{
    [Fact]
    public void CorrectChooseOnTrueCondition()
    {
        IDateTime valueOnTrue = new DateTime(
            new Date(new UShort(3), new UShort(2), new UShort(2001)),
            new Time(
                new UShort(4),
                new UShort(5),
                new UShort(6),
                new UShort(7),
                new UShort(8),
                new UShort(9)
            )
        );
        IDateTime valueOnFalse = new DateTime(
            new Date(new UShort(12), new UShort(11), new UShort(2010)),
            new Time(
                new UShort(13),
                new UShort(14),
                new UShort(15),
                new UShort(16),
                new UShort(17),
                new UShort(18)
            )
        );
        IDateTime choice = new DateTimeChoice(new True(), valueOnTrue, valueOnFalse);
        Assert.Equal(
            new MaterializedDateTime(valueOnTrue).Value,
            new MaterializedDateTime(choice).Value
        );
        Assert.Equal(valueOnTrue.Nanosecond.NumberValue, choice.Nanosecond.NumberValue);
    }

    [Fact]
    public void CorrectChooseOnFalseCondition()
    {
        IDateTime valueOnTrue = new DateTime(
            new Date(new UShort(3), new UShort(2), new UShort(2001)),
            new Time(
                new UShort(4),
                new UShort(5),
                new UShort(6),
                new UShort(7),
                new UShort(8),
                new UShort(9)
            )
        );
        IDateTime valueOnFalse = new DateTime(
            new Date(new UShort(12), new UShort(11), new UShort(2010)),
            new Time(
                new UShort(13),
                new UShort(14),
                new UShort(15),
                new UShort(16),
                new UShort(17),
                new UShort(18)
            )
        );
        IDateTime choice = new DateTimeChoice(new False(), valueOnTrue, valueOnFalse);
        Assert.Equal(
            new MaterializedDateTime(valueOnFalse).Value,
            new MaterializedDateTime(choice).Value
        );
        Assert.Equal(valueOnFalse.Nanosecond.NumberValue, choice.Nanosecond.NumberValue);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DateTimeChoice(
                new True(),
                new RandomDateTime(),
                new RandomDateTime()
            ).Equals(
                new DateTimeChoice(new True(), new RandomDateTime(), new RandomDateTime())
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DateTimeChoice(
                new True(),
                new RandomDateTime(),
                new RandomDateTime()
            ).Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DateTimeChoice(
                new True(),
                new RandomDateTime(),
                new RandomDateTime()
            ).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DateTimeChoice(
                new True(),
                new RandomDateTime(),
                new RandomDateTime()
            ).ToString()
        );
    }
}
