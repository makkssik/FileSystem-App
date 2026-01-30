using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Iterators;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.TreeHandlers.TreeList;

public class TreeListParamsHandler : IRequestHandler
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

        while (iterator.HasNext())
        {
            string? token = iterator.Current();
            iterator.Advance();

            if (token == "-d")
            {
                if (iterator.HasNext() == false)
                    return null;

                string? depth = iterator.Current();
                iterator.Advance();

                if (string.IsNullOrWhiteSpace(depth))
                    return null;

                builder?.WithFlag("-d", depth);
            }
        }

        if (_nextHandler is null)
            return builder;

        return _nextHandler.Handle(request, builder);
    }
}