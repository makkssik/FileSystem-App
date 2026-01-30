namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

public sealed record ConnectionState
{
    public int Value { get; }

    public ConnectionState(int value)
    {
        Value = value;
    }

    public static implicit operator ConnectionState(int value) => new(value);

    public static ConnectionState Connected => new(0);

    public static ConnectionState Disconnected => new(1);
}