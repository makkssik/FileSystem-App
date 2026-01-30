using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.TreeHandlers;

public class TreeHandler : IRequestHandler
{
    private readonly IRequestHandler _subcommandHandler;

    private IRequestHandler? _nextHandler;

    public TreeHandler(IRequestHandler subcommandHandler)
    {
        _subcommandHandler = subcommandHandler;
    }

    public IRequestHandler SetNext(IRequestHandler nextHandler)
    {
        _nextHandler = nextHandler;
        return nextHandler;
    }

    public ICommandBuilder? Handle(CommandRequest request, ICommandBuilder? builder)
    {
        if (request.CommandName != "tree")
            return _nextHandler?.Handle(request, builder);

        builder?.WithCommandName("tree");

        return _subcommandHandler.Handle(request, builder);
    }
}