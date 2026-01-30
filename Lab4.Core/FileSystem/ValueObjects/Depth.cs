namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

public sealed record Depth
{
    public int Value { get; }

    public Depth(int value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Depth have to be > 0");
        }

        Value = value;
    }

    public static implicit operator Depth(int value) => new(value);
}