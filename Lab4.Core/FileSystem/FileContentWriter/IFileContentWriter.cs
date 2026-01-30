namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileContentWriter;

public interface IFileContentWriter
{
    void Write(IEnumerable<string> lines);
}