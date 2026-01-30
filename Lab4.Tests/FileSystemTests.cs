using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ChainBuilder;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Commands.ConnectionProxy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileContentWriter;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.TreePrinter;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Visitor;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class FileSystemTests
{
    [Fact]
    public void Connect_ShouldReturnAlreadyConnected_WhenCalledTwoTimes()
    {
        var fileSystem = new LocalFileSystem();
        var connection = new Connection(fileSystem);
        SystemPath root = "/home";

        FileSystemResult first = connection.Connect(root, "local");
        FileSystemResult second = connection.Connect(root, "local");

        Assert.IsType<FileSystemResult.Success>(first);
        Assert.IsType<FileSystemResult.AlreadyConnected>(second);
    }

    [Fact]
    public void Parse_ShouldCreateConnectCommand_WhenInputIsConnect()
    {
        IFileSystem fileSystem = new LocalFileSystem();
        IConnection connection = new Connection(fileSystem);
        IPathResolver resolver = new UnixPathResolver();
        IFileSystemVisitor treeVisitor = new ConsoleTreePrinter();
        IFileContentWriter fileWriter = new ConsoleFileWriter();
        IHandlerChainBuilder chainBuilder = new HandlerChainBuilder(connection, resolver, fileSystem, fileWriter, treeVisitor);
        var parser = new CommandParser(connection, chainBuilder);

        ICommand command = parser.ParserCommand("connect /home");

        Assert.IsType<ConnectCommand>(command);
    }

    [Fact]
    public void Parse_ShouldCreateTreeListCommand_WhenInputIsTreeList()
    {
        IFileSystem fileSystem = new LocalFileSystem();
        IConnection connection = new Connection(fileSystem);
        IPathResolver resolver = new UnixPathResolver();
        IFileSystemVisitor treeVisitor = new ConsoleTreePrinter();
        IFileContentWriter fileWriter = new ConsoleFileWriter();
        IHandlerChainBuilder chainBuilder = new HandlerChainBuilder(connection, resolver, fileSystem, fileWriter, treeVisitor);
        var parser = new CommandParser(connection, chainBuilder);

        ICommand command = parser.ParserCommand("tree list -d 3");

        ConnectionProxyCommand proxyCommand = Assert.IsType<ConnectionProxyCommand>(command);
        Assert.IsType<TreeListCommand>(proxyCommand.ProxyCommand);
    }

    [Fact]
    public void Parse_ShouldCreateFileMoveCommand_WhenInputIsFileMove()
    {
        IFileSystem fileSystem = new LocalFileSystem();
        IConnection connection = new Connection(fileSystem);
        IPathResolver resolver = new UnixPathResolver();
        IFileSystemVisitor treeVisitor = new ConsoleTreePrinter();
        IFileContentWriter fileWriter = new ConsoleFileWriter();
        IHandlerChainBuilder chainBuilder = new HandlerChainBuilder(connection, resolver, fileSystem, fileWriter, treeVisitor);
        var parser = new CommandParser(connection, chainBuilder);

        ICommand command = parser.ParserCommand("file move src.txt dst");

        ConnectionProxyCommand proxyCommand = Assert.IsType<ConnectionProxyCommand>(command);
        Assert.IsType<FileMoveCommand>(proxyCommand.ProxyCommand);
    }

    [Fact]
    public void Parse_ShouldCreateTreeGotoCommand_WhenInputIsTreeGoto()
    {
        IFileSystem fileSystem = new LocalFileSystem();
        IConnection connection = new Connection(fileSystem);
        IPathResolver resolver = new UnixPathResolver();
        IFileSystemVisitor treeVisitor = new ConsoleTreePrinter();
        IFileContentWriter fileWriter = new ConsoleFileWriter();
        IHandlerChainBuilder chainBuilder = new HandlerChainBuilder(connection, resolver, fileSystem, fileWriter, treeVisitor);
        var parser = new CommandParser(connection, chainBuilder);

        ICommand command = parser.ParserCommand("tree goto home");

        ConnectionProxyCommand proxyCommand = Assert.IsType<ConnectionProxyCommand>(command);
        Assert.IsType<TreeGotoCommand>(proxyCommand.ProxyCommand);
    }

    [Fact]
    public void Parse_ShouldCreateFileShowCommand_WhenInputIsFileShow()
    {
        IFileSystem fileSystem = new LocalFileSystem();
        IConnection connection = new Connection(fileSystem);
        IPathResolver resolver = new UnixPathResolver();
        IFileSystemVisitor treeVisitor = new ConsoleTreePrinter();
        IFileContentWriter fileWriter = new ConsoleFileWriter();
        IHandlerChainBuilder chainBuilder = new HandlerChainBuilder(connection, resolver, fileSystem, fileWriter, treeVisitor);
        var parser = new CommandParser(connection, chainBuilder);

        ICommand command = parser.ParserCommand("file show text.txt");

        ConnectionProxyCommand proxyCommand = Assert.IsType<ConnectionProxyCommand>(command);
        Assert.IsType<FileShowCommand>(proxyCommand.ProxyCommand);
    }

    [Fact]
    public void Parse_ShouldCreateFileCopyCommand_WhenInputIsFileCopy()
    {
        IFileSystem fileSystem = new LocalFileSystem();
        IConnection connection = new Connection(fileSystem);
        IPathResolver resolver = new UnixPathResolver();
        IFileSystemVisitor treeVisitor = new ConsoleTreePrinter();
        IFileContentWriter fileWriter = new ConsoleFileWriter();
        IHandlerChainBuilder chainBuilder = new HandlerChainBuilder(connection, resolver, fileSystem, fileWriter, treeVisitor);
        var parser = new CommandParser(connection, chainBuilder);

        ICommand command = parser.ParserCommand("file copy a.txt b.txt");

        ConnectionProxyCommand proxyCommand = Assert.IsType<ConnectionProxyCommand>(command);
        Assert.IsType<FileCopyCommand>(proxyCommand.ProxyCommand);
    }

    [Fact]
    public void Parse_ShouldCreateFileDeleteCommand_WhenInputIsFileDelete()
    {
        IFileSystem fileSystem = new LocalFileSystem();
        IConnection connection = new Connection(fileSystem);
        IPathResolver resolver = new UnixPathResolver();
        IFileSystemVisitor treeVisitor = new ConsoleTreePrinter();
        IFileContentWriter fileWriter = new ConsoleFileWriter();
        IHandlerChainBuilder chainBuilder = new HandlerChainBuilder(connection, resolver, fileSystem, fileWriter, treeVisitor);
        var parser = new CommandParser(connection, chainBuilder);

        ICommand command = parser.ParserCommand("file delete text.txt");

        ConnectionProxyCommand proxyCommand = Assert.IsType<ConnectionProxyCommand>(command);
        Assert.IsType<FileDeleteCommand>(proxyCommand.ProxyCommand);
    }

    [Fact]
    public void Parse_ShouldCreateFileRenameCommand_WhenInputIsFileRename()
    {
        IFileSystem fileSystem = new LocalFileSystem();
        IConnection connection = new Connection(fileSystem);
        IPathResolver resolver = new UnixPathResolver();
        IFileSystemVisitor treeVisitor = new ConsoleTreePrinter();
        IFileContentWriter fileWriter = new ConsoleFileWriter();
        IHandlerChainBuilder chainBuilder = new HandlerChainBuilder(connection, resolver, fileSystem, fileWriter, treeVisitor);
        var parser = new CommandParser(connection, chainBuilder);

        ICommand command = parser.ParserCommand("file rename a.txt b.txt");

        ConnectionProxyCommand proxyCommand = Assert.IsType<ConnectionProxyCommand>(command);
        Assert.IsType<FileRenameCommand>(proxyCommand.ProxyCommand);
    }

    [Fact]
    public void Parse_ShouldCreateDisconnectCommand_WhenInputIsDisconnect()
    {
        IFileSystem fileSystem = new LocalFileSystem();
        IConnection connection = new Connection(fileSystem);
        IPathResolver resolver = new UnixPathResolver();
        IFileSystemVisitor treeVisitor = new ConsoleTreePrinter();
        IFileContentWriter fileWriter = new ConsoleFileWriter();
        IHandlerChainBuilder chainBuilder = new HandlerChainBuilder(connection, resolver, fileSystem, fileWriter, treeVisitor);
        var parser = new CommandParser(connection, chainBuilder);

        ICommand command = parser.ParserCommand("disconnect");

        Assert.IsType<DisconnectCommand>(command);
    }
}