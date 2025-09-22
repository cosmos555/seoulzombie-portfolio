using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 명령 관리자
/// 명령 실행, 취소, 재실행 기능을 제공합니다.
/// </summary>
public class CommandManager : MonoBehaviour
{
    private static CommandManager _instance;
    public static CommandManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<CommandManager>();
                if (_instance == null)
                {
                    GameObject commandManager = new GameObject("CommandManager");
                    _instance = commandManager.AddComponent<CommandManager>();
                    DontDestroyOnLoad(commandManager);
                }
            }
            return _instance;
        }
    }

    [Header("설정")]
    public int maxHistorySize = 50;

    // 명령 히스토리
    private Stack<ICommand> undoHistory = new Stack<ICommand>();
    private Stack<ICommand> redoHistory = new Stack<ICommand>();

    // 현재 실행 중인 명령들 (동시 실행용)
    private List<ICommand> currentCommands = new List<ICommand>();

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 명령 실행
    /// </summary>
    public void ExecuteCommand(ICommand command)
    {
        if (command == null) return;

        try
        {
            command.Execute();

            // 실행 취소 가능한 명령만 히스토리에 추가
            if (command.CanUndo)
            {
                undoHistory.Push(command);

                // 히스토리 크기 제한
                if (undoHistory.Count > maxHistorySize)
                {
                    var oldCommands = new Stack<ICommand>();
                    for (int i = 0; i < maxHistorySize; i++)
                    {
                        oldCommands.Push(undoHistory.Pop());
                    }
                    undoHistory = oldCommands;
                }

                // 새 명령 실행 시 redo 히스토리 초기화
                redoHistory.Clear();
            }

            Debug.Log($"명령 실행: {command.Description}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"명령 실행 실패: {command.Description}, 오류: {e.Message}");
        }
    }

    /// <summary>
    /// 마지막 명령 취소
    /// </summary>
    public bool UndoLastCommand()
    {
        if (undoHistory.Count == 0) return false;

        ICommand lastCommand = undoHistory.Pop();

        try
        {
            lastCommand.Undo();
            redoHistory.Push(lastCommand);

            Debug.Log($"명령 취소: {lastCommand.Description}");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"명령 취소 실패: {lastCommand.Description}, 오류: {e.Message}");
            undoHistory.Push(lastCommand); // 실패시 다시 추가
            return false;
        }
    }

    /// <summary>
    /// 마지막 취소 명령 재실행
    /// </summary>
    public bool RedoLastCommand()
    {
        if (redoHistory.Count == 0) return false;

        ICommand lastUndoneCommand = redoHistory.Pop();

        try
        {
            lastUndoneCommand.Execute();
            undoHistory.Push(lastUndoneCommand);

            Debug.Log($"명령 재실행: {lastUndoneCommand.Description}");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"명령 재실행 실패: {lastUndoneCommand.Description}, 오류: {e.Message}");
            redoHistory.Push(lastUndoneCommand); // 실패시 다시 추가
            return false;
        }
    }

    /// <summary>
    /// 모든 히스토리 초기화
    /// </summary>
    public void ClearHistory()
    {
        undoHistory.Clear();
        redoHistory.Clear();
        Debug.Log("명령 히스토리 초기화");
    }

    /// <summary>
    /// 취소 가능 여부
    /// </summary>
    public bool CanUndo()
    {
        return undoHistory.Count > 0;
    }

    /// <summary>
    /// 재실행 가능 여부
    /// </summary>
    public bool CanRedo()
    {
        return redoHistory.Count > 0;
    }

    /// <summary>
    /// 현재 히스토리 상태 정보
    /// </summary>
    public string GetHistoryInfo()
    {
        return $"Undo: {undoHistory.Count}, Redo: {redoHistory.Count}";
    }

    /// <summary>
    /// 배치 명령 실행 (여러 명령을 한 번에)
    /// </summary>
    public void ExecuteBatchCommands(ICommand[] commands)
    {
        if (commands == null || commands.Length == 0) return;

        var batchCommand = new BatchCommand(commands);
        ExecuteCommand(batchCommand);
    }

    private void Update()
    {
        // 디버그용 키보드 단축키
        if (Input.GetKeyDown(KeyCode.Z) && Input.GetKey(KeyCode.LeftControl))
        {
            UndoLastCommand();
        }

        if (Input.GetKeyDown(KeyCode.Y) && Input.GetKey(KeyCode.LeftControl))
        {
            RedoLastCommand();
        }
    }
}

/// <summary>
/// 배치 명령 (여러 명령을 하나로 묶음)
/// </summary>
public class BatchCommand : ICommand
{
    private ICommand[] commands;

    public bool CanUndo { get; private set; }
    public string Description { get; private set; }

    public BatchCommand(ICommand[] commands)
    {
        this.commands = commands;
        CanUndo = true;

        // 모든 명령이 취소 가능해야 배치 명령도 취소 가능
        foreach (var command in commands)
        {
            if (!command.CanUndo)
            {
                CanUndo = false;
                break;
            }
        }

        Description = $"배치 명령 ({commands.Length}개)";
    }

    public void Execute()
    {
        foreach (var command in commands)
        {
            command.Execute();
        }
    }

    public void Undo()
    {
        // 역순으로 취소
        for (int i = commands.Length - 1; i >= 0; i--)
        {
            commands[i].Undo();
        }
    }
}