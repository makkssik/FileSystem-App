using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Composite;

public class FileNode : IFileSystemNode
{
    private readonly SystemPath _path;

    public FileNode(SystemPath path)
    {
        _path = path;
    }

    public void Accept(IFileSystemVisitor visitor, Depth depth)
    {
        visitor.VisitFile(_path, depth);
    }
}