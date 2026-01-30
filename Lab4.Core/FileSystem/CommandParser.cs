using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ChainBuilder;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public class CommandParser
{
    private readonly IRequestHandler _rootHandler;

    public CommandParser(IConnection connection, IHandlerChainBuilder chainBuilder)
    {
        _rootHandler = chainBuilder.Build();
    }

    public ICommand ParserCommand(string line)
    {
        var request = new CommandRequest(line.Split(' '));
        ICommandBuilder? builder = _rootHandler.Handle(request, null);

        if (builder is null)
            throw new InvalidOperationException("Unknown command");

        return builder.Build();
    }
}
