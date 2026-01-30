using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ChainBuilder;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileContentWriter;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.TreePrinter;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class Program
{
    public static void Main(string[] args)
    {
        IFileSystem fileSystem = new LocalFileSystem();
        var connection = new Connection(fileSystem);
        IPathResolver resolver = new UnixPathResolver();

        IFileSystemVisitor treeVisitor = new ConsoleTreePrinter();
        IFileContentWriter fileWriter = new ConsoleFileWriter();

        IHandlerChainBuilder chainBuilder = new HandlerChainBuilder(connection, resolver, fileSystem, fileWriter, treeVisitor);
        var parser = new CommandParser(connection, chainBuilder);
        var handler = new CommandHandler(parser);

        HandleResult result = new HandleResult.Continuing();
        while (result is not HandleResult.ExitHandling)
        {
            SystemPath? currentPath = connection.GetCurrentPath();
            Console.Write($"{currentPath?.Value}> ");

            string? line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
            {
                result = new HandleResult.Continuing();
                continue;
            }

            result = handler.Handle(line);
        }
    }
}
