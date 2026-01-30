using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Iterators;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.FileHandlers.FileShow;

public class FileShowModeHandler : IRequestHandler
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
            return _nextHandler?.Handle(request, builder);

        while (iterator.HasNext())
        {
            string? token = iterator.Current();
            iterator.Advance();

            if (token == "-m")
            {
                if (iterator.HasNext() == false)
                    return null;

                string? mode = iterator.Current();
                iterator.Advance();

                if (string.IsNullOrWhiteSpace(mode))
                    return null;

                builder?.WithFlag("-m", mode);
            }
        }

        if (_nextHandler is null)
            return builder;

        return _nextHandler.Handle(request, builder);
    }
}