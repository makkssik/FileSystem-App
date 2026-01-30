using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;

public interface ICommand
{
    FileSystemResult Execute();
}