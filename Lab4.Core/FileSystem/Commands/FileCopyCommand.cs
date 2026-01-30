using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands.ConnectionProxy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;

public class FileCopyCommand : IConnectionProxyCommand
{
    private readonly IPathResolver _resolver;

    private readonly IFileSystem _fileSystem;

    private readonly SystemPath _fromPath;

    private readonly SystemPath _toPath;

    public FileCopyCommand(IPathResolver resolver, IFileSystem fileSystem, SystemPath fromPath, SystemPath toPath)
    {
        _resolver = resolver;
        _fileSystem = fileSystem;
        _fromPath = fromPath;
        _toPath = toPath;
    }

    public FileSystemResult Execute(SystemPath rootPath, SystemPath currentPath)
    {
        SystemPath resolvedFromPath = _resolver.ResolvePath(rootPath, currentPath, _fromPath);
        SystemPath resolvedToPath = _resolver.ResolvePath(rootPath, currentPath, _toPath);

        FileSystemResult result = _fileSystem.Copy(resolvedFromPath, resolvedToPath);
        return result;
    }
}