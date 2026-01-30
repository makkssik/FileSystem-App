using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Composite;

public class DirectoryNode : IFileSystemNode
{
    private readonly SystemPath _path;

    public DirectoryNode(SystemPath path)
    {
        _path = path;
    }

    public void Accept(IFileSystemVisitor visitor, Depth depth)
    {
        visitor.VisitDirectory(_path, depth);
    }
}