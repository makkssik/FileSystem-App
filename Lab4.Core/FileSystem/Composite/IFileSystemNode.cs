using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Composite;

public interface IFileSystemNode
{
    void Accept(IFileSystemVisitor visitor, Depth depth);
}