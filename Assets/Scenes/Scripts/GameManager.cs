using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("棋盘设置")]
    public int aiDepth = 4;      // ai 搜索深度

    [Header("预制体与UI")]
    public GameObject cellPrefab; // 格子预制体
    public GameObject xPrefab;
    public GameObject oPrefab;
    public Text gameInfoText;
    public Transform boardParent; // 棋盘父物体（用于容纳格子）

    public Transform piecesParent;   // 棋子父物体（用于层级管理）

    public BoardBackground boardBackground;  // 关联棋盘背景

    private GameObject[,] placedPieces;

    [Header("格子样式")]
    public float cellSize = 100f; // 单个格子大小
    public float spacing = 5f; // 格子间距

    private string currentPlayer = "X";
    private string[,] board; // 动态大小的棋盘数组
    private bool gameOver = false;
    private Dictionary<(int, int), GameObject> cellDict = new Dictionary<(int, int), GameObject>();
    private TicTacToeAI ticTacToeAi;



    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // 初始化棋盘
        InitializeBoard();

    }

        // AI自动落子
    private void AIMakeMove()
    {

        (int row, int col) bestMove = ticTacToeAi.GetBestMove(board);
        Debug.Log($"计算出棋子位置 {bestMove.row}{bestMove.col}");

        // AI执行最优落子
        if (bestMove.row != -1)
        {
            MakeMove(bestMove.row, bestMove.col);
        }
    }


    // 初始化棋盘（生成格子+设置布局）
    private void InitializeBoard()
    {
        int boardSize = GameSettings.Instance.BoardSize;
        int winCondition = GameSettings.Instance.WinCondition;
        // 初始化棋盘数组
        board = new string[boardSize, boardSize];

        placedPieces = new GameObject[boardSize, boardSize];

         // 初始化AI
        ticTacToeAi = new TicTacToeAI(boardSize, winCondition, aiDepth);

        // 清空现有格子
        foreach (Transform child in piecesParent)
        {
            Destroy(child.gameObject);
        }


        // 调整棋盘父物体大小（适配格子总数）
        RectTransform boardRect = piecesParent.GetComponent<RectTransform>();
        if (boardRect != null)
        {
            float totalSize = cellSize * boardSize + spacing * (boardSize - 1);
            boardRect.sizeDelta = new Vector2(totalSize, totalSize);
        }

        UpdateGameInfo();
    }

    private void UpdateGameInfo()
    {
        var playName = "";
        if (gameOver)
        {
            if (CheckWin("X"))
                gameInfoText.text = "你获胜了！！！";
            else if (CheckWin("O"))
                gameInfoText.text = "AI获胜, 你输了";
            else
                gameInfoText.text = "平局！";
        }
        else
        {    if(currentPlayer == "X")
              {
                 playName = "你";
              }else{
                 playName = "AI";
              }
            gameInfoText.text = $"当前回合: {playName}";
        }
    }

    public void MakeMove(int row, int col)
    {

        if (board == null)
        {
            Debug.LogError("MakeMove 失败：board 数组未初始化！请先调用 InitializeBoard");
            return;
        }
        int boardSize = GameSettings.Instance.BoardSize;
        // 校验落子合法性（适配动态大小）
        if (gameOver || row < 0 || row >= boardSize || col < 0 || col >= boardSize || board[row, col] != null)
            return;

        // 记录落子并实例化棋子
        board[row, col] = currentPlayer;

            // 计算位置和缩放比例
        float scaleFactor;
        Vector3 piecePosition = CalculatePiecePositionAndSize(row, col, out scaleFactor);

        GameObject piecePrefab = currentPlayer == "X" ? xPrefab : oPrefab;
        GameObject newPiece = Instantiate(piecePrefab, piecePosition, Quaternion.identity, piecesParent);

//        Debug.Log($"生成棋子：{currentPlayer}，位置：{piecePosition}，父物体：{piecesParent.name}");

        // 设置棋子大小（关键：根据格子尺寸动态缩放）
        newPiece.transform.localScale = Vector3.one * scaleFactor;

        // 记录已放置的棋子
        placedPieces[row, col] = newPiece;

        // 检查游戏结束
        if (CheckWin(currentPlayer) || CheckDraw())
        {
            gameOver = true;
            UpdateGameInfo();
            return;
        }

        // 切换玩家
        currentPlayer = currentPlayer == "X" ? "O" : "X";
        UpdateGameInfo();

        // AI 落子触发（假设O是AI）
        if (currentPlayer == "O" && !gameOver)
        {
            // 延迟0.5秒落子（模拟思考，提升体验）
            Invoke(nameof(AIMakeMove), 0.5f);
        }
    }

        /// 计算棋子在世界空间中的位置
    private Vector3 CalculatePiecePositionAndSize(int row, int col, out float scaleFactor)
    {
        int boardSize = GameSettings.Instance.BoardSize;
        // 获取棋盘的RectTransform和尺寸
        RectTransform boardRect = boardBackground.GetComponent<RectTransform>();
        float boardWidth = boardBackground.boardWidth;
        float boardHeight = boardBackground.boardHeight;

        // 计算单个格子的尺寸
        float cellWidth = boardWidth / boardSize;
        float cellHeight = boardHeight / boardSize;

        // 计算格子中心点的本地坐标（基于棋盘的本地坐标系，原点在棋盘中心）
        float localX = -boardWidth / 2 + cellWidth * (col + 0.5f);  // 列方向偏移
        float localY = boardHeight / 2 - cellHeight * (row + 0.5f); // 行方向偏移

        // 正确的坐标转换：将棋盘本地坐标转换为世界坐标
        Vector3 worldPos = boardRect.TransformPoint(new Vector2(localX, localY));


        // 确保Z轴位置正确（避免与棋盘重叠）
        worldPos.z = -1;  // 棋子显示在棋盘上方

        // 0.8f 表示棋子大小为格子的80%，可根据需要调整
        scaleFactor = Mathf.Min(cellWidth, cellHeight) * 0.8f / 100f;
        // 除以100是因为UI默认缩放单位与像素的换算（可根据实际情况调整）

        return worldPos;
    }

    // 检查是否获胜
    private bool CheckWin(string player)
    {
        int boardSize = GameSettings.Instance.BoardSize;
        int winCondition = GameSettings.Instance.WinCondition;
        // 检查水平方向
        for (int row = 0; row < boardSize; row++)
        {
            for (int col = 0; col <= boardSize - winCondition; col++)
            {
                bool win = true;
                for (int k = 0; k < winCondition; k++)
                {
                    if (board[row, col + k] != player)
                    {
                        win = false;
                        break;
                    }
                }
                if (win) return true;
            }
        }

        // 检查垂直方向
        for (int col = 0; col < boardSize; col++)
        {
            for (int row = 0; row <= boardSize - winCondition; row++)
            {
                bool win = true;
                for (int k = 0; k < winCondition; k++)
                {
                    if (board[row + k, col] != player)
                    {
                        win = false;
                        break;
                    }
                }
                if (win) return true;
            }
        }

        // 检查右下对角线（\）
        for (int row = 0; row <= boardSize - winCondition; row++)
        {
            for (int col = 0; col <= boardSize - winCondition; col++)
            {
                bool win = true;
                for (int k = 0; k < winCondition; k++)
                {
                    if (board[row + k, col + k] != player)
                    {
                        win = false;
                        break;
                    }
                }
                if (win) return true;
            }
        }

        // 检查左下对角线（/）
        for (int row = 0; row <= boardSize - winCondition; row++)
        {
            for (int col = winCondition - 1; col < boardSize; col++)
            {
                bool win = true;
                for (int k = 0; k < winCondition; k++)
                {
                    if (board[row + k, col - k] != player)
                    {
                        win = false;
                        break;
                    }
                }
                if (win) return true;
            }
        }

        return false;
    }

    // 检查平局
    private bool CheckDraw()
    {
        int boardSize = GameSettings.Instance.BoardSize;
        for (int i = 0; i < boardSize; i++)
        {
            for (int j = 0; j < boardSize; j++)
            {
                if (board[i, j] == null)
                    return false;
            }
        }
        return true;
    }

    public void RestartGame()
    {
        Debug.Log("RestartGame");
        // 清除棋盘
        gameOver = false;
        currentPlayer = "X";
        InitializeBoard(); // 重新初始化棋盘
    }
}