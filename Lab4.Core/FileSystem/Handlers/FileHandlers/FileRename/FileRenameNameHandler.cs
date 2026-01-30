using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Iterators;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.FileHandlers.FileRename;

public class FileRenameNameHandler : IRequestHandler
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

        string? name = iterator.Current();
        iterator.Advance();

        if (string.IsNullOrWhiteSpace(name))
            return null;

        builder?.WithArgument(name);

        if (_nextHandler is null)
            return builder;

        return _nextHandler.Handle(request, builder);
    }
}