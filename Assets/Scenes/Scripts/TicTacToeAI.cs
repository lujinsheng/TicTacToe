using System;
using System.Collections.Generic;
using UnityEngine;

public class TicTacToeAI
{
    // 配置参数
    private int _boardSize;
    private int _winCondition;
    private int _maxDepth;
    private int _evaluationRange;

    // 玩家标记
    public const string EMPTY = "";
    public const string PLAYER = "X";
    public const string AI = "O";

    // 评分权重
    private const int WIN_SCORE = 1000000;
    private const int BLOCK_WIN_SCORE = 900000;
    private const int THREE_IN_ROW_SCORE = 10000;
    private const int BLOCK_THREE_SCORE = 9000;
    private const int TWO_IN_ROW_SCORE = 1000;
    private const int BLOCK_TWO_SCORE = 900;
    private const int CENTER_BONUS = 50;
    private const int EDGE_BONUS = 20;

    // 随机数生成器
    private System.Random _random = new System.Random();

    public TicTacToeAI(int boardSize, int winCondition, int maxDepth = 3)
    {
        _boardSize = boardSize;
        _winCondition = winCondition;
        _maxDepth = maxDepth;
        _evaluationRange = Mathf.Min(2, winCondition - 1);
    }


    // 获取AI的最佳落子位置（确保返回有效位置）
    public (int row, int col) GetBestMove(string[,] board)
    {

        List<(int row, int col)> allEmptyPositions = GetAllEmptyPositions(board);

        // 安全检查：如果没有空位，返回(-1,-1)表示平局
        if (allEmptyPositions.Count == 0)
            return (-1, -1);

        // 创建棋盘拷贝
        string[,] tempBoard = (string[,])board.Clone();

        // 检查是否有即时获胜的落子
        var winningMove = FindWinningMove(tempBoard, AI);
        if (winningMove != (-1, -1))
            return winningMove;

        // 检查是否需要阻挡玩家的获胜落子
        var blockingMove = FindWinningMove(tempBoard, PLAYER);
        if (blockingMove != (-1, -1))
            return blockingMove;

        // 收集所有候选位置及其评分
        List<(int row, int col, int score)> candidateMoves = new List<(int, int, int)>();
        int alpha = int.MinValue;
        int beta = int.MaxValue;

        foreach (var move in allEmptyPositions) // 直接使用所有空位置作为候选
        {
            tempBoard[move.row, move.col] = AI;
            int score = Minimax(tempBoard, _maxDepth - 1, false, alpha, beta);
            tempBoard[move.row, move.col] = EMPTY; // 撤销落子

            candidateMoves.Add((move.row, move.col, score));
            alpha = Mathf.Max(alpha, score);
        }

        // 安全检查：如果候选列表为空，从空位置中随机选择
        if (candidateMoves.Count == 0)
        {
            return GetRandomEmptyPosition(allEmptyPositions);
        }

        // 找到最高评分
        int maxScore = int.MinValue;
        foreach (var move in candidateMoves)
        {
            if (move.score > maxScore)
                maxScore = move.score;
        }

        // 收集所有最高评分的候选位置
        List<(int row, int col)> bestMoves = new List<(int, int)>();
        foreach (var move in candidateMoves)
        {
            if (move.score == maxScore)
                bestMoves.Add((move.row, move.col));
        }

        // 安全检查：如果最佳列表为空，从空位置中随机选择
        if (bestMoves.Count == 0)
        {
            return GetRandomEmptyPosition(allEmptyPositions);
        }

        // 从最佳候选位置中随机选择一个
        int randomBestIndex = _random.Next(bestMoves.Count);
        return bestMoves[randomBestIndex];
    }


    //获取所有空位置
    private List<(int row, int col)> GetAllEmptyPositions(string[,] board)
    {
        List<(int row, int col)> emptyPositions = new List<(int row, int col)>();

        for (int i = 0; i < _boardSize; i++)
        {
            for (int j = 0; j < _boardSize; j++)
            {
                if (string.IsNullOrEmpty(board[i, j]))
                {
                    emptyPositions.Add((i, j));
                }
            }
        }

        return emptyPositions;
    }


    // 从空位置中随机选择一个
    private (int row, int col) GetRandomEmptyPosition(List<(int row, int col)> emptyPositions)
    {
        if (emptyPositions.Count == 0)
            return (-1, -1);

        int randomIndex = _random.Next(emptyPositions.Count);
        return emptyPositions[randomIndex];
    }


    // 极小极大算法
    private int Minimax(string[,] board, int depth, bool isMaximizing, int alpha, int beta)
    {
        // 检查游戏状态
        int gameResult = EvaluateGameState(board);
        if (depth == 0 || gameResult != 0)
            return gameResult;

        // 获取所有空位置
        var emptyPositions = GetAllEmptyPositions(board);

        // 平局
        if (emptyPositions.Count == 0)
            return 0;

        if (isMaximizing)
        {
            int maxScore = int.MinValue;

            foreach (var move in emptyPositions)
            {
                board[move.row, move.col] = AI;
                int score = Minimax(board, depth - 1, false, alpha, beta);
                board[move.row, move.col] = EMPTY;

                maxScore = Mathf.Max(score, maxScore);
                alpha = Mathf.Max(alpha, score);

                if (beta <= alpha)
                    break;
            }

            return maxScore;
        }
        else
        {
            int minScore = int.MaxValue;

            foreach (var move in emptyPositions)
            {
                board[move.row, move.col] = PLAYER;
                int score = Minimax(board, depth - 1, true, alpha, beta);
                board[move.row, move.col] = EMPTY;

                minScore = Mathf.Min(score, minScore);
                beta = Mathf.Min(beta, score);

                if (beta <= alpha)
                    break;
            }

            return minScore;
        }
    }


    private int EvaluateGameState(string[,] board)
    {
        if (CheckWin(board, PLAYER))
            return -WIN_SCORE;

        if (CheckWin(board, AI))
            return WIN_SCORE;

        return EvaluateBoard(board);
    }

    private int EvaluateBoard(string[,] board)
    {
        int score = 0;

        for (int i = 0; i < _boardSize; i++)
        {
            for (int j = 0; j < _boardSize; j++)
            {
                if (string.IsNullOrEmpty(board[i, j]))
                    continue;

                score += EvaluateLine(board, i, j, 0, 1);
                score += EvaluateLine(board, i, j, 1, 0);
                score += EvaluateLine(board, i, j, 1, 1);
                score += EvaluateLine(board, i, j, 1, -1);
                score += EvaluatePositionValue(i, j, board[i, j]);
            }
        }

        return score;
    }

    private int EvaluatePositionValue(int row, int col, string player)
    {
        int value = 0;
        float center = _boardSize / 2f;

        if (_boardSize == 3 && row == 1 && col == 1)
        {
            value += CENTER_BONUS;
        }
        else
        {
            float distanceFromCenter = Mathf.Sqrt(
                Mathf.Pow(row - center, 2) + Mathf.Pow(col - center, 2));

            if (distanceFromCenter < 2)
                value += CENTER_BONUS;
            else if (row == 0 || row == _boardSize - 1 || col == 0 || col == _boardSize - 1)
            {
                if (!(row == 0 && col == 0) &&
                    !(row == 0 && col == _boardSize - 1) &&
                    !(row == _boardSize - 1 && col == 0) &&
                    !(row == _boardSize - 1 && col == _boardSize - 1))
                {
                    value += EDGE_BONUS;
                }
            }
        }

        return player == AI ? value : -value;
    }

    private int EvaluateLine(string[,] board, int row, int col, int dirRow, int dirCol)
    {
        string player = board[row, col];
        int baseScore = 0;

        int count = 1;
        int emptySpaces = 0;

        // 正向检查
        for (int i = 1; i < _winCondition; i++)
        {
            int newRow = row + dirRow * i;
            int newCol = col + dirCol * i;

            if (!IsValidPosition(newRow, newCol))
            {
                break;
            }

            if (board[newRow, newCol] == player)
                count++;
            else if (string.IsNullOrEmpty(board[newRow, newCol]))
            {
                emptySpaces++;
                break;
            }
            else
            {
                break;
            }
        }

        // 反向检查
        for (int i = 1; i < _winCondition; i++)
        {
            int newRow = row - dirRow * i;
            int newCol = col - dirCol * i;

            if (!IsValidPosition(newRow, newCol))
            {
                break;
            }

            if (board[newRow, newCol] == player)
                count++;
            else if (string.IsNullOrEmpty(board[newRow, newCol]))
            {
                emptySpaces++;
                break;
            }
            else
            {
                break;
            }
        }

        // 评分逻辑
        if (count >= _winCondition)
        {
            baseScore = player == AI ? WIN_SCORE : -WIN_SCORE;
        }
        else if (count == _winCondition - 1 && emptySpaces >= 1)
        {
            baseScore = player == AI ? THREE_IN_ROW_SCORE : -BLOCK_THREE_SCORE;
        }
        else if (count == _winCondition - 2 && emptySpaces >= 1)
        {
            baseScore = player == AI ? TWO_IN_ROW_SCORE : -BLOCK_TWO_SCORE;
        }

        // 添加随机因子
        if (baseScore != 0)
        {
            baseScore += _random.Next(-5, 6);
        }

        return baseScore;
    }

    private (int row, int col) FindWinningMove(string[,] board, string player)
    {
        var emptyPositions = GetAllEmptyPositions(board);

        foreach (var pos in emptyPositions)
        {
            board[pos.row, pos.col] = player;
            bool isWin = CheckWin(board, player);
            board[pos.row, pos.col] = EMPTY;

            if (isWin)
                return pos;
        }
        return (-1, -1);
    }

    public bool CheckWin(string[,] board, string player)
    {
        for (int i = 0; i < _boardSize; i++)
        {
            for (int j = 0; j < _boardSize; j++)
            {
                if (board[i, j] == player)
                {
                    if (CheckDirection(board, i, j, 0, 1, player) ||
                        CheckDirection(board, i, j, 1, 0, player) ||
                        CheckDirection(board, i, j, 1, 1, player) ||
                        CheckDirection(board, i, j, 1, -1, player))
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private bool CheckDirection(string[,] board, int row, int col, int dirRow, int dirCol, string player)
    {
        int count = 1;

        for (int i = 1; i < _winCondition; i++)
        {
            int newRow = row + dirRow * i;
            int newCol = col + dirCol * i;

            if (!IsValidPosition(newRow, newCol) || board[newRow, newCol] != player)
                break;

            count++;
        }

        return count >= _winCondition;
    }

    private bool IsValidPosition(int row, int col)
    {
        return row >= 0 && row < _boardSize && col >= 0 && col < _boardSize;
    }
}
