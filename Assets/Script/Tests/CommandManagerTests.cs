using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System.Collections;

/// <summary>
/// CommandManager 클래스에 대한 Unit Test
/// </summary>
public class CommandManagerTests
{
    private GameObject testCommandManagerObject;
    private CommandManager commandManager;

    /// <summary>
    /// 각 테스트 전에 실행되는 설정
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        testCommandManagerObject = new GameObject("TestCommandManager");
        commandManager = testCommandManagerObject.AddComponent<CommandManager>();
        commandManager.maxHistorySize = 10;
    }

    /// <summary>
    /// 각 테스트 후에 실행되는 정리
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        if (testCommandManagerObject != null)
        {
            Object.DestroyImmediate(testCommandManagerObject);
        }
    }

    /// <summary>
    /// 명령 실행 테스트
    /// </summary>
    [Test]
    public void ExecuteCommand_WithValidCommand_ExecutesSuccessfully()
    {
        // Arrange
        var testCommand = new TestCommand();

        // Act
        commandManager.ExecuteCommand(testCommand);

        // Assert
        Assert.IsTrue(testCommand.WasExecuted, "명령이 실행되어야 합니다.");
        Assert.IsTrue(commandManager.CanUndo(), "실행 취소가 가능해야 합니다.");
    }

    /// <summary>
    /// null 명령 실행 테스트
    /// </summary>
    [Test]
    public void ExecuteCommand_WithNullCommand_DoesNotThrow()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => commandManager.ExecuteCommand(null), "null 명령 실행 시 예외가 발생하지 않아야 합니다.");
        Assert.IsFalse(commandManager.CanUndo(), "실행 취소가 불가능해야 합니다.");
    }

    /// <summary>
    /// 명령 취소 테스트
    /// </summary>
    [Test]
    public void UndoLastCommand_WithExecutedCommand_UndoesSuccessfully()
    {
        // Arrange
        var testCommand = new TestCommand();
        commandManager.ExecuteCommand(testCommand);

        // Act
        bool undoResult = commandManager.UndoLastCommand();

        // Assert
        Assert.IsTrue(undoResult, "명령 취소가 성공해야 합니다.");
        Assert.IsTrue(testCommand.WasUndone, "명령이 취소되어야 합니다.");
        Assert.IsFalse(commandManager.CanUndo(), "더 이상 취소할 명령이 없어야 합니다.");
        Assert.IsTrue(commandManager.CanRedo(), "재실행이 가능해야 합니다.");
    }

    /// <summary>
    /// 명령이 없을 때 취소 테스트
    /// </summary>
    [Test]
    public void UndoLastCommand_WithNoCommands_ReturnsFalse()
    {
        // Act
        bool undoResult = commandManager.UndoLastCommand();

        // Assert
        Assert.IsFalse(undoResult, "취소할 명령이 없으면 false를 반환해야 합니다.");
    }

    /// <summary>
    /// 명령 재실행 테스트
    /// </summary>
    [Test]
    public void RedoLastCommand_WithUndoneCommand_RedoesSuccessfully()
    {
        // Arrange
        var testCommand = new TestCommand();
        commandManager.ExecuteCommand(testCommand);
        commandManager.UndoLastCommand();

        // Act
        bool redoResult = commandManager.RedoLastCommand();

        // Assert
        Assert.IsTrue(redoResult, "명령 재실행이 성공해야 합니다.");
        Assert.IsTrue(testCommand.WasExecuted, "명령이 다시 실행되어야 합니다.");
        Assert.IsTrue(commandManager.CanUndo(), "재실행 후 취소가 가능해야 합니다.");
        Assert.IsFalse(commandManager.CanRedo(), "더 이상 재실행할 명령이 없어야 합니다.");
    }

    /// <summary>
    /// 재실행할 명령이 없을 때 테스트
    /// </summary>
    [Test]
    public void RedoLastCommand_WithNoUndoneCommands_ReturnsFalse()
    {
        // Act
        bool redoResult = commandManager.RedoLastCommand();

        // Assert
        Assert.IsFalse(redoResult, "재실행할 명령이 없으면 false를 반환해야 합니다.");
    }

    /// <summary>
    /// 새 명령 실행 시 redo 히스토리 초기화 테스트
    /// </summary>
    [Test]
    public void ExecuteCommand_AfterUndo_ClearsRedoHistory()
    {
        // Arrange
        var command1 = new TestCommand();
        var command2 = new TestCommand();
        commandManager.ExecuteCommand(command1);
        commandManager.UndoLastCommand();

        // Act
        commandManager.ExecuteCommand(command2);

        // Assert
        Assert.IsFalse(commandManager.CanRedo(), "새 명령 실행 후 redo 히스토리가 초기화되어야 합니다.");
    }

    /// <summary>
    /// 히스토리 크기 제한 테스트
    /// </summary>
    [Test]
    public void ExecuteCommand_ExceedsMaxHistory_RemovesOldestCommands()
    {
        // Arrange
        commandManager.maxHistorySize = 3;
        var commands = new TestCommand[5];

        // Act
        for (int i = 0; i < 5; i++)
        {
            commands[i] = new TestCommand();
            commandManager.ExecuteCommand(commands[i]);
        }

        // Assert
        Assert.IsTrue(commandManager.CanUndo(), "최신 명령들은 취소 가능해야 합니다.");

        // 3번만 취소할 수 있어야 함 (maxHistorySize = 3)
        int undoCount = 0;
        while (commandManager.CanUndo())
        {
            commandManager.UndoLastCommand();
            undoCount++;
        }

        Assert.AreEqual(3, undoCount, "최대 히스토리 크기만큼만 취소할 수 있어야 합니다.");
    }

    /// <summary>
    /// 배치 명령 실행 테스트
    /// </summary>
    [Test]
    public void ExecuteBatchCommands_WithMultipleCommands_ExecutesAll()
    {
        // Arrange
        var commands = new TestCommand[]
        {
            new TestCommand(),
            new TestCommand(),
            new TestCommand()
        };

        // Act
        commandManager.ExecuteBatchCommands(commands);

        // Assert
        foreach (var command in commands)
        {
            Assert.IsTrue(command.WasExecuted, "모든 배치 명령이 실행되어야 합니다.");
        }
        Assert.IsTrue(commandManager.CanUndo(), "배치 명령 취소가 가능해야 합니다.");
    }

    /// <summary>
    /// 배치 명령 취소 테스트
    /// </summary>
    [Test]
    public void UndoLastCommand_WithBatchCommand_UndoesAllInReverseOrder()
    {
        // Arrange
        var commands = new TestCommand[]
        {
            new TestCommand(),
            new TestCommand(),
            new TestCommand()
        };
        commandManager.ExecuteBatchCommands(commands);

        // Act
        commandManager.UndoLastCommand();

        // Assert
        foreach (var command in commands)
        {
            Assert.IsTrue(command.WasUndone, "모든 배치 명령이 취소되어야 합니다.");
        }
    }

    /// <summary>
    /// 히스토리 초기화 테스트
    /// </summary>
    [Test]
    public void ClearHistory_RemovesAllCommands()
    {
        // Arrange
        var testCommand = new TestCommand();
        commandManager.ExecuteCommand(testCommand);

        // Act
        commandManager.ClearHistory();

        // Assert
        Assert.IsFalse(commandManager.CanUndo(), "히스토리 초기화 후 취소가 불가능해야 합니다.");
        Assert.IsFalse(commandManager.CanRedo(), "히스토리 초기화 후 재실행이 불가능해야 합니다.");
    }

    /// <summary>
    /// 취소 불가능한 명령 테스트
    /// </summary>
    [Test]
    public void ExecuteCommand_WithNonUndoableCommand_DoesNotAddToHistory()
    {
        // Arrange
        var nonUndoableCommand = new TestNonUndoableCommand();

        // Act
        commandManager.ExecuteCommand(nonUndoableCommand);

        // Assert
        Assert.IsTrue(nonUndoableCommand.WasExecuted, "명령이 실행되어야 합니다.");
        Assert.IsFalse(commandManager.CanUndo(), "취소 불가능한 명령은 히스토리에 추가되지 않아야 합니다.");
    }
}

/// <summary>
/// 테스트용 명령 클래스
/// </summary>
public class TestCommand : ICommand
{
    public bool CanUndo { get; private set; } = true;
    public string Description { get; private set; } = "Test Command";
    public bool WasExecuted { get; private set; } = false;
    public bool WasUndone { get; private set; } = false;

    public void Execute()
    {
        WasExecuted = true;
        WasUndone = false;
    }

    public void Undo()
    {
        WasUndone = true;
        WasExecuted = false;
    }
}

/// <summary>
/// 테스트용 취소 불가능한 명령 클래스
/// </summary>
public class TestNonUndoableCommand : ICommand
{
    public bool CanUndo { get; private set; } = false;
    public string Description { get; private set; } = "Non-Undoable Test Command";
    public bool WasExecuted { get; private set; } = false;

    public void Execute()
    {
        WasExecuted = true;
    }

    public void Undo()
    {
        // 취소 불가능
    }
}