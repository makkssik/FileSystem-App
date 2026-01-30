using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands.ConnectionProxy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;

public class FileDeleteCommand : IConnectionProxyCommand
{
    private readonly IPathResolver _resolver;

    private readonly IFileSystem _fileSystem;

    private readonly SystemPath _targetPath;

    public FileDeleteCommand(IPathResolver resolver, IFileSystem fileSystem, SystemPath targetPath)
    {
        _resolver = resolver;
        _fileSystem = fileSystem;
        _targetPath = targetPath;
    }

    public FileSystemResult Execute(SystemPath rootPath, SystemPath currentPath)
    {
        SystemPath resolvedPath = _resolver.ResolvePath(rootPath, currentPath, _targetPath);
        FileSystemResult result = _fileSystem.Delete(resolvedPath);
        return result;
    }
}