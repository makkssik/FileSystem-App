using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Iterators;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.FileHandlers.FileCopy;

public class FileCopyPathHandler : IRequestHandler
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

        string? pathFrom = iterator.Current();
        iterator.Advance();

        if (iterator.HasNext() == false)
            return null;

        string? pathTo = iterator.Current();
        iterator.Advance();

        if (string.IsNullOrWhiteSpace(pathFrom) || string.IsNullOrWhiteSpace(pathTo))
            return null;

        builder?.WithArgument(pathFrom);
        builder?.WithArgument(pathTo);

        if (_nextHandler is null)
            return builder;

        return _nextHandler.Handle(request, builder);
    }
}