namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

public sealed record SystemPath
{
    public string Value { get; }

    public SystemPath(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Path cannot be empty");
        }

        Value = value;
    }

    public static implicit operator SystemPath(string value) => new(value);
}