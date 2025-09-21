using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class BoardBackground : MonoBehaviour
{
    [Header("棋盘参数")]

    public float boardWidth = 1000f; // 棋盘总宽度
    public float boardHeight = 1000f; // 棋盘总高度
    public Color lineColor = Color.blue; // 网格线颜色
    public float lineThickness = 2f; // 网格线粗细

    private RectTransform boardRect;

    void Start()
    {
        boardRect = GetComponent<RectTransform>();
        // 设置棋盘背景大小
        boardRect.sizeDelta = new Vector2(boardWidth, boardHeight);
        // 生成网格线
        GenerateGridLines();
    }


    // 生成横向和纵向的网格线
    private void GenerateGridLines()
    {
        int boardSize = GameSettings.Instance.BoardSize;
        // 计算每个格子的大小（宽和高）
        float cellWidth = boardWidth / boardSize;
        float cellHeight = boardHeight / boardSize;

        // 生成横向线条
        for (int i = 1; i < boardSize; i++)
        {
            float yPos = -i * cellHeight + (boardHeight / 2);

            GameObject line = new GameObject($"HorizontalLine_{i}");
            line.transform.SetParent(transform);

            Image lineImage = line.AddComponent<Image>();
            lineImage.color = lineColor;

            RectTransform lineRect = line.GetComponent<RectTransform>();
            lineRect.anchorMin = new Vector2(0, 0.5f);
            lineRect.anchorMax = new Vector2(1, 0.5f);
            lineRect.sizeDelta = new Vector2(0, lineThickness); // 宽度充满棋盘，高度为线粗
            lineRect.anchoredPosition = new Vector2(0, yPos);
        }

        // 生成纵向线条
        for (int j = 1; j < boardSize; j++)
        {
            float xPos = j * cellWidth - (boardWidth / 2); 

            GameObject line = new GameObject($"VerticalLine_{j}");
            line.transform.SetParent(transform);

            Image lineImage = line.AddComponent<Image>();
            lineImage.color = lineColor;

            RectTransform lineRect = line.GetComponent<RectTransform>();
            lineRect.anchorMin = new Vector2(0.5f, 0);
            lineRect.anchorMax = new Vector2(0.5f, 1);
            lineRect.sizeDelta = new Vector2(lineThickness, 0); // 高度充满棋盘，宽度为线粗
            lineRect.anchoredPosition = new Vector2(xPos, 0);
        }
    }


    //重新生成棋盘

    public void RegenerateBoard()
    {
        // 清除旧线条
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
        // 重新生成
        GenerateGridLines();
    }
}
