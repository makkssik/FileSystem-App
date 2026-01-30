using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Iterators;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.FileHandlers.FileDelete;

public class FileDeleteHandler : IRequestHandler
{
    private readonly IConnection _connection;
    private readonly IPathResolver _resolver;
    private readonly IFileSystem _fileSystem;
    private readonly IRequestHandler _inner;
    private IRequestHandler? _nextHandler;

    public FileDeleteHandler(IRequestHandler inner, IConnection connection, IPathResolver resolver, IFileSystem fileSystem)
    {
        _inner = inner;
        _connection = connection;
        _resolver = resolver;
        _fileSystem = fileSystem;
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

        if (subcommand != "delete")
            return _nextHandler?.Handle(request, builder);

        builder ??= new FileDeleteCommandBuilder(_connection, _resolver, _fileSystem);
        builder.WithSubcommandName("delete");
        iterator.Advance();

        return _inner.Handle(request, builder);
    }
}