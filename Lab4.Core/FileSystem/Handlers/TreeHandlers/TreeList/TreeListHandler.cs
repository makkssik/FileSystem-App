using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Iterators;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.TreeHandlers.TreeList;

public class TreeListHandler : IRequestHandler
{
    private readonly IConnection _connection;
    private readonly IFileSystem _fileSystem;
    private readonly IFileSystemVisitor _visitor;
    private readonly IRequestHandler _inner;

    private IRequestHandler? _nextHandler;

    public TreeListHandler(IRequestHandler inner, IConnection connection, IFileSystem fileSystem, IFileSystemVisitor visitor)
    {
        _inner = inner;
        _connection = connection;
        _fileSystem = fileSystem;
        _visitor = visitor;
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

        if (subcommand != "list")
            return _nextHandler?.Handle(request, builder);

        builder ??= new TreeListCommandBuilder(_connection, _fileSystem, _visitor);
        builder.WithSubcommandName("list");
        iterator.Advance();

        return _inner.Handle(request, builder);
    }
}