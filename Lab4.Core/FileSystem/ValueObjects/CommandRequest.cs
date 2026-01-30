using System.Collections.Immutable;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

public sealed record CommandRequest
{
    public string CommandName { get; }

    public IReadOnlyList<string> Arguments { get; }

    public CommandRequest(string[] lines)
    {
        if (lines is null || lines.Length == 0)
        {
            throw new ArgumentException("lines are null or empty");
        }

        CommandName = lines[0];

        if (lines.Length > 1)
        {
            Arguments = lines.Skip(1).ToImmutableList();
        }
        else
        {
            Arguments = ImmutableList<string>.Empty;
        }
    }
}