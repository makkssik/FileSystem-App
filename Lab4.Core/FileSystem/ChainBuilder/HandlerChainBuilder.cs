using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Entities;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.FileContentWriter;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.ConnectionCommandHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.DisconnectCommandHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.FileHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.FileHandlers.FileCopy;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.FileHandlers.FileDelete;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.FileHandlers.FileMove;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.FileHandlers.FileRename;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.FileHandlers.FileShow;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.TreeHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.TreeHandlers.TreeGoto;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Handlers.TreeHandlers.TreeList;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Resolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.Visitor;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem.ChainBuilder;

public class HandlerChainBuilder : IHandlerChainBuilder
{
    private readonly IConnection _connection;
    private readonly IPathResolver _resolver;
    private readonly IFileSystem _fileSystem;
    private readonly IFileContentWriter _writer;
    private readonly IFileSystemVisitor _visitor;

    public HandlerChainBuilder(IConnection connection, IPathResolver resolver, IFileSystem fileSystem, IFileContentWriter writer, IFileSystemVisitor visitor)
    {
        _connection = connection;
        _resolver = resolver;
        _fileSystem = fileSystem;
        _writer = writer;
        _visitor = visitor;
    }

    public IRequestHandler Build()
    {
        var connectRoot = new ConnectHandler(new PathHandler(new ModeHandler()), _connection);

        var disconnect = new DisconnectHandler(_connection);

        var treeGotoPath = new TreeGotoPathHandler();
        var treeListParams = new TreeListParamsHandler();

        var treeGoto = new TreeGotoHandler(treeGotoPath, _connection, _resolver);
        var treeList = new TreeListHandler(treeListParams, _connection, _fileSystem, _visitor);
        treeGoto.SetNext(treeList);

        var treeRoot = new TreeHandler(treeGoto);

        var fileShowMode = new FileShowModeHandler();
        var fileShowPath = new FileShowPathHandler(fileShowMode);
        var fileShow = new FileShowHandler(fileShowPath, _connection, _resolver, _fileSystem, _writer);

        var fileMovePath = new FileMovePathHandler();
        var fileMove = new FileMoveHandler(fileMovePath, _connection, _resolver, _fileSystem);

        var fileCopyPath = new FileCopyPathHandler();
        var fileCopy = new FileCopyHandler(fileCopyPath, _connection, _resolver, _fileSystem);

        var fileDeletePath = new FileDeletePathHandler();
        var fileDelete = new FileDeleteHandler(fileDeletePath, _connection, _resolver, _fileSystem);

        var fileRenameName = new FileRenameNameHandler();
        var fileRenamePath = new FileRenamePathHandler(fileRenameName);
        var fileRename = new FileRenameHandler(fileRenamePath, _connection, _resolver, _fileSystem);

        fileShow.SetNext(fileMove);
        fileMove.SetNext(fileCopy);
        fileCopy.SetNext(fileDelete);
        fileDelete.SetNext(fileRename);

        var fileRoot = new FileHandler(fileShow);

        connectRoot.SetNext(disconnect);
        disconnect.SetNext(treeRoot);
        treeRoot.SetNext(fileRoot);

        return connectRoot;
    }
}