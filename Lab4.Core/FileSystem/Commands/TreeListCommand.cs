using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands.ConnectionProxy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;

public class TreeListCommand : IConnectionProxyCommand
{
    private readonly IFileSystem _fileSystem;

    private readonly Depth _depth;

    private readonly IFileSystemVisitor _visitor;

    public TreeListCommand(IFileSystem fileSystem, Depth depth, IFileSystemVisitor visitor)
    {
        _fileSystem = fileSystem;
        _depth = depth;
        _visitor = visitor;
    }

    public FileSystemResult Execute(SystemPath rootPath, SystemPath currentPath)
    {
        return _fileSystem.Enumerate(currentPath, _depth, _visitor);
    }
}