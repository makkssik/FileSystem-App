namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;

public abstract record FileSystemResult
{
    private FileSystemResult() { }

    public sealed record Success() : FileSystemResult;

    public sealed record NotFound() : FileSystemResult;

    public sealed record InvalidPath() : FileSystemResult;

    public sealed record NameCollision() : FileSystemResult;

    public sealed record AlreadyConnected() : FileSystemResult;

    public sealed record NotConnected() : FileSystemResult;
}