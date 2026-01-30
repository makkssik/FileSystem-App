using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.TreePrinter;

public class ConsoleTreePrinter : IFileSystemVisitor
{
    private readonly string _dirSymbol;

    private readonly string _fileSymbol;

    public ConsoleTreePrinter(string dirSymbol = "📁", string fileSymbol = "📄")
    {
        _dirSymbol = dirSymbol;
        _fileSymbol = fileSymbol;
    }

    public void VisitDirectory(SystemPath path, Depth depth)
    {
        SystemName name = Path.GetFileName(path.Value);
        Console.WriteLine($"{_dirSymbol} {name.Value}");
    }

    public void VisitFile(SystemPath path, Depth depth)
    {
        SystemName name = Path.GetFileName(path.Value);
        Console.WriteLine($"{_fileSymbol} {name.Value}");
    }
}