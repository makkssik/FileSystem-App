using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands.ConnectionProxy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;

public class FileRenameCommand : IConnectionProxyCommand
{
    private readonly IPathResolver _resolver;

    private readonly IFileSystem _fileSystem;

    private readonly SystemPath _targetPath;

    private readonly SystemName _newName;

    public FileRenameCommand(IPathResolver resolver, IFileSystem fileSystem, SystemPath targetPath, SystemName newName)
    {
        _resolver = resolver;
        _fileSystem = fileSystem;
        _targetPath = targetPath;
        _newName = newName;
    }

    public FileSystemResult Execute(SystemPath rootPath, SystemPath currentPath)
    {
        SystemPath resolvedPath = _resolver.ResolvePath(rootPath, currentPath, _targetPath);
        FileSystemResult result = _fileSystem.Rename(resolvedPath, _newName);
        return result;
    }
}