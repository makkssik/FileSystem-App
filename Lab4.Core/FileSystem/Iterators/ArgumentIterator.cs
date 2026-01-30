namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Iterators;

public class ArgumentIterator
{
    private readonly IReadOnlyList<string> _arguments;

    public int Position { get; private set; }

    public ArgumentIterator(IReadOnlyList<string> arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);

        _arguments = arguments;
        Position = 0;
    }

    public bool HasNext() => Position < _arguments.Count;

    public string? Current()
    {
        if (Position < _arguments.Count)
        {
            return _arguments[Position];
        }

        return null;
    }

    public void Advance()
    {
        if (Position < _arguments.Count)
        {
            Position++;
        }
    }

    public string? Next()
    {
        if (HasNext() == false)
        {
            return null;
        }

        string value = _arguments[Position];
        Position++;
        return value;
    }
}