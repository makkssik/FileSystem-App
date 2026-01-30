using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Iterators;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.FileHandlers.FileRename;

public class FileRenamePathHandler : IRequestHandler
{
    private readonly IRequestHandler _inner;

    private IRequestHandler? _nextHandler;

    public FileRenamePathHandler(IRequestHandler inner)
    {
        _inner = inner;
    }

    public IRequestHandler SetNext(IRequestHandler nextHandler)
    {
        _nextHandler = nextHandler;
        return nextHandler;
    }

    public ICommandBuilder? Handle(CommandRequest request, ICommandBuilder? builder)
    {
        var iterator = new ArgumentIterator(request.Arguments);

        if (iterator.HasNext() == false)
            return null;

        iterator.Advance();

        if (iterator.HasNext() == false)
            return null;

        string? path = iterator.Current();
        iterator.Advance();

        if (string.IsNullOrWhiteSpace(path))
            return null;

        builder?.WithArgument(path);

        if (_nextHandler is not null)
            return _nextHandler.Handle(request, builder);

        return _inner.Handle(request, builder);
    }
}