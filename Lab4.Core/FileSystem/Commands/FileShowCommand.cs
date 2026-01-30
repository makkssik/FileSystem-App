using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands.ConnectionProxy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileContentWriter;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;

public class FileShowCommand : IConnectionProxyCommand
{
    private readonly IPathResolver _resolver;

    private readonly IFileSystem _fileSystem;

    private readonly SystemPath _inputPath;

    private readonly IFileContentWriter _writer;

    public FileShowCommand(IPathResolver resolver, IFileSystem fileSystem, SystemPath inputPath, IFileContentWriter writer)
    {
        _resolver = resolver;
        _fileSystem = fileSystem;
        _inputPath = inputPath;
        _writer = writer;
    }

    public FileSystemResult Execute(SystemPath rootPath, SystemPath currentPath)
    {
        SystemPath resolvedPath = _resolver.ResolvePath(rootPath, currentPath, _inputPath);

        var lines = new List<string>();
        FileSystemResult readResult = _fileSystem.Read(resolvedPath, lines);
        if (readResult is FileSystemResult.Success)
        {
            _writer.Write(lines);
        }

        return readResult;
    }
}