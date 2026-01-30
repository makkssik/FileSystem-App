using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.DisconnectCommandHandlers;

public class DisconnectHandler : IRequestHandler
{
    private readonly IConnection _connection;
    private IRequestHandler? _nextHandler;

    public DisconnectHandler(IConnection connection)
    {
        _connection = connection;
    }

    public IRequestHandler SetNext(IRequestHandler nextHandler)
    {
        _nextHandler = nextHandler;
        return nextHandler;
    }

    public ICommandBuilder? Handle(CommandRequest request, ICommandBuilder? builder)
    {
        if (request.CommandName != "disconnect")
            return _nextHandler?.Handle(request, builder);

        builder ??= new DisconnectCommandBuilder(_connection);
        builder.WithCommandName("disconnect");

        return builder;
    }
}