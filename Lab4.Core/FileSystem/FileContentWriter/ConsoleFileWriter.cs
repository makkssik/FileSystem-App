namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileContentWriter;

public class ConsoleFileWriter : IFileContentWriter
{
    public void Write(IEnumerable<string> lines)
    {
        foreach (string line in lines)
        {
            Console.WriteLine(line);
        }
    }
}