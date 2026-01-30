namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public abstract record HandleResult
{
    private HandleResult() { }

    public sealed record Continuing() : HandleResult;

    public sealed record ExitHandling() : HandleResult;

    public sealed record ErrorOccured() : HandleResult;
}