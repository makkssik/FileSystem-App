using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;

public interface IPathResolver
{
    SystemPath ResolvePath(SystemPath rootPath, SystemPath currentPath, SystemPath inputPath);
}