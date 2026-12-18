using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Bool;
using Pure.Primitives.Choices.Time;
using Pure.Primitives.Materialized.Time;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Time;

namespace Pure.Primitives.Choices.Tests.Time;

using Time = Primitives.Time.Time;

public sealed record TimeChoiceTests
{
    [Fact]
    public void CorrectChooseOnTrueCondition()
    {
        ITime valueOnTrue = new Time(
            new UShort(4),
            new UShort(5),
            new UShort(6),
            new UShort(7),
            new UShort(8),
            new UShort(9)
        );
        ITime valueOnFalse = new Time(
            new UShort(13),
            new UShort(14),
            new UShort(15),
            new UShort(16),
            new UShort(17),
            new UShort(18)
        );
        ITime choice = new TimeChoice(new True(), valueOnTrue, valueOnFalse);
        Assert.Equal(
            new MaterializedTime(valueOnTrue).Value,
            new MaterializedTime(choice).Value
        );
        Assert.Equal(valueOnTrue.Nanosecond.NumberValue, choice.Nanosecond.NumberValue);
    }

    [Fact]
    public void CorrectChooseOnFalseCondition()
    {
        ITime valueOnTrue = new Time(
            new UShort(4),
            new UShort(5),
            new UShort(6),
            new UShort(7),
            new UShort(8),
            new UShort(9)
        );
        ITime valueOnFalse = new Time(
            new UShort(13),
            new UShort(14),
            new UShort(15),
            new UShort(16),
            new UShort(17),
            new UShort(18)
        );
        ITime choice = new TimeChoice(new False(), valueOnTrue, valueOnFalse);
        Assert.Equal(
            new MaterializedTime(valueOnFalse).Value,
            new MaterializedTime(choice).Value
        );
        Assert.Equal(valueOnFalse.Nanosecond.NumberValue, choice.Nanosecond.NumberValue);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new TimeChoice(new True(), new RandomTime(), new RandomTime()).Equals(
                new TimeChoice(new True(), new RandomTime(), new RandomTime())
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new TimeChoice(new True(), new RandomTime(), new RandomTime()).Equals(
                new object()
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new TimeChoice(new True(), new RandomTime(), new RandomTime()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new TimeChoice(new True(), new RandomTime(), new RandomTime()).ToString()
        );
    }
}
