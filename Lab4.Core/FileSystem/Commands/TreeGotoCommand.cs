using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands.ConnectionProxy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;

public class TreeGotoCommand : IConnectionProxyCommand
{
    private readonly IPathResolver _resolver;

    private readonly SystemPath _inputPath;

    private readonly IConnection _connection;

    public TreeGotoCommand(IConnection connection, IPathResolver resolver, SystemPath inputPath)
    {
        _connection = connection;
        _resolver = resolver;
        _inputPath = inputPath;
    }

    public FileSystemResult Execute(SystemPath rootPath, SystemPath currentPath)
    {
        SystemPath resolvedPath = _resolver.ResolvePath(rootPath, currentPath, _inputPath);

        FileSystemResult result = _connection.ChangeCurrent(resolvedPath);
        return result;
    }
}