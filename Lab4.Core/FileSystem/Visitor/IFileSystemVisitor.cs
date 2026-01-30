using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Visitor;

public interface IFileSystemVisitor
{
    void VisitFile(SystemPath path, Depth depth);

    void VisitDirectory(SystemPath path, Depth depth);
}