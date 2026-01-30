using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Iterators;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.FileHandlers.FileDelete;

public class FileDeletePathHandler : IRequestHandler
{
    private IRequestHandler? _nextHandler;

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

        if (_nextHandler is null)
            return builder;

        return _nextHandler.Handle(request, builder);
    }
}