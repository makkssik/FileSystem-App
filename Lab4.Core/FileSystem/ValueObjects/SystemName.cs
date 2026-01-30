namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

public sealed record SystemName
{
    public string Value { get; }

    public SystemName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Name cannot be empty");
        }

        Value = value;
    }

    public static implicit operator SystemName(string value) => new(value);
}