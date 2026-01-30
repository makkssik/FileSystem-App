using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Composite;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;

public class LocalFileSystem : IFileSystem
{
    public FileSystemResult Copy(SystemPath pathFrom, SystemPath pathTo)
    {
        if (File.Exists(pathFrom.Value) == false)
        {
            return new FileSystemResult.NotFound();
        }

        SystemPath newPath = Path.Combine(pathTo.Value, Path.GetFileName(pathFrom.Value));
        if (File.Exists(newPath.Value))
        {
            return new FileSystemResult.NameCollision();
        }

        Directory.CreateDirectory(pathTo.Value);
        File.Copy(pathFrom.Value, newPath.Value);
        return new FileSystemResult.Success();
    }

    public FileSystemResult Delete(SystemPath path)
    {
        if (File.Exists(path.Value) == false)
        {
            return new FileSystemResult.NotFound();
        }

        File.Delete(path.Value);
        return new FileSystemResult.Success();
    }

    public FileSystemResult Enumerate(SystemPath path, Depth depth, IFileSystemVisitor visitor)
    {
        if (Directory.Exists(path.Value) == false)
        {
            return new FileSystemResult.NotFound();
        }

        var pathStack = new Stack<SystemPath>();
        var depthStack = new Stack<Depth>();

        pathStack.Push(path);
        depthStack.Push(0);

        while (pathStack.Count > 0)
        {
            SystemPath current = pathStack.Pop();
            Depth currentDepth = depthStack.Pop();

            new DirectoryNode(current).Accept(visitor, currentDepth);

            if (currentDepth.Value >= depth.Value)
                continue;

            Depth nextDepth = currentDepth.Value + 1;

            foreach (SystemPath filePath in Directory.EnumerateFiles(current.Value))
            {
                new FileNode(filePath.Value).Accept(visitor, nextDepth);
            }

            foreach (SystemPath subDirectory in Directory.EnumerateDirectories(current.Value))
            {
                pathStack.Push(subDirectory);
                depthStack.Push(nextDepth);
            }
        }

        return new FileSystemResult.Success();
    }

    public FileSystemResult Move(SystemPath pathFrom, SystemPath pathTo)
    {
        if (File.Exists(pathFrom.Value) == false)
        {
            return new FileSystemResult.NotFound();
        }

        SystemPath newPath = Path.Combine(pathTo.Value, Path.GetFileName(pathFrom.Value));
        if (File.Exists(newPath.Value))
        {
            return new FileSystemResult.NameCollision();
        }

        Directory.CreateDirectory(pathTo.Value);
        File.Move(pathFrom.Value, newPath.Value);
        return new FileSystemResult.Success();
    }

    public FileSystemResult Read(SystemPath path, ICollection<string> output)
    {
        if (File.Exists(path.Value) == false)
        {
            return new FileSystemResult.NotFound();
        }

        foreach (string line in File.ReadLines(path.Value))
        {
            output.Add(line);
        }

        return new FileSystemResult.Success();
    }

    public FileSystemResult Rename(SystemPath path, SystemName newName)
    {
        if (File.Exists(path.Value) == false)
        {
            return new FileSystemResult.NotFound();
        }

        SystemPath directoryPath = Path.GetDirectoryName(path.Value) ?? string.Empty;
        SystemPath newPath = Path.Combine(directoryPath.Value, newName.Value);
        if (File.Exists(newPath.Value))
        {
            return new FileSystemResult.NameCollision();
        }

        File.Move(path.Value, newPath.Value);
        return new FileSystemResult.Success();
    }

    public FileSystemResult CheckDirectoryExists(SystemPath path)
    {
        if (Directory.Exists(path.Value) == false)
        {
            return new FileSystemResult.NotFound();
        }

        return new FileSystemResult.Success();
    }
}