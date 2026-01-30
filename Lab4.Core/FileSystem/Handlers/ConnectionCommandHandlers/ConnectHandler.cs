using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.ConnectionCommandHandlers;

public class ConnectHandler : IRequestHandler
{
    private readonly IConnection _connection;
    private readonly IRequestHandler _inner;
    private IRequestHandler? _nextHandler;

    public ConnectHandler(IRequestHandler inner, IConnection connection)
    {
        _inner = inner;
        _connection = connection;
    }

    public IRequestHandler SetNext(IRequestHandler nextHandler)
    {
        _nextHandler = nextHandler;
        return nextHandler;
    }

    public ICommandBuilder? Handle(CommandRequest request, ICommandBuilder? builder)
    {
        if (request.CommandName != "connect")
            return _nextHandler?.Handle(request, builder);

        builder ??= new ConnectCommandBuilder(_connection);
        builder.WithCommandName("connect");

        return _inner.Handle(request, builder);
    }
}