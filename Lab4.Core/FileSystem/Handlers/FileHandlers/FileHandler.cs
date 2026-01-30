using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.CommandBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.FileHandlers;

public class FileHandler : IRequestHandler
{
    private readonly IRequestHandler _inner;
    private IRequestHandler? _nextHandler;

    public FileHandler(IRequestHandler inner)
    {
        _inner = inner;
    }

    public IRequestHandler SetNext(IRequestHandler nextHandler)
    {
        _nextHandler = nextHandler;
        return nextHandler;
    }

    public ICommandBuilder? Handle(CommandRequest request, ICommandBuilder? builder)
    {
        if (request.CommandName != "file")
            return _nextHandler?.Handle(request, builder);

        builder?.WithCommandName("file");
        return _inner.Handle(request, builder);
    }
}