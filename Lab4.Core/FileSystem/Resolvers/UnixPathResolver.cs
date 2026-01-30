using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;

public class UnixPathResolver : IPathResolver
{
    public SystemPath ResolvePath(SystemPath rootPath, SystemPath currentPath, SystemPath inputPath)
    {
        SystemPath rawPath;
        if (inputPath.Value.StartsWith('/'))
        {
            rawPath = Path.Combine(rootPath.Value, inputPath.Value.TrimStart('/'));
        }
        else
        {
            rawPath = Path.Combine(currentPath.Value, inputPath.Value);
        }

        if (Path.GetFullPath(rawPath.Value).StartsWith(Path.GetFullPath(rootPath.Value)) == false)
        {
            throw new InvalidOperationException("Path escapes root");
        }

        return new SystemPath(Path.GetFullPath(rawPath.Value));
    }
}