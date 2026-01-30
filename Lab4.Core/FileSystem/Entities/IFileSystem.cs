using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;

public interface IFileSystem
{
    FileSystemResult Enumerate(SystemPath path, Depth depth, IFileSystemVisitor visitor);

    FileSystemResult Read(SystemPath path, ICollection<string> output);

    FileSystemResult Move(SystemPath pathFrom, SystemPath pathTo);

    FileSystemResult Copy(SystemPath pathFrom, SystemPath pathTo);

    FileSystemResult Delete(SystemPath path);

    FileSystemResult Rename(SystemPath path, SystemName newName);

    FileSystemResult CheckDirectoryExists(SystemPath path);
}
