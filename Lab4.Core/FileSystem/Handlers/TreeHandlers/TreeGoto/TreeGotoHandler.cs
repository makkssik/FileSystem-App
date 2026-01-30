using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Iterators;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.TreeHandlers.TreeGoto;

public class TreeGotoHandler : IRequestHandler
{
    private readonly IConnection _connection;
    private readonly IPathResolver _resolver;
    private readonly IRequestHandler _inner;
    private IRequestHandler? _nextHandler;

    public TreeGotoHandler(IRequestHandler inner, IConnection connection, IPathResolver resolver)
    {
        _inner = inner;
        _connection = connection;
        _resolver = resolver;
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
            return _nextHandler?.Handle(request, builder);

        string? subcommand = iterator.Current();

        if (subcommand != "goto")
            return _nextHandler?.Handle(request, builder);

        builder ??= new TreeGotoCommandBuilder(_connection, _resolver);
        builder.WithSubcommandName("goto");
        iterator.Advance();

        return _inner.Handle(request, builder);
    }
}