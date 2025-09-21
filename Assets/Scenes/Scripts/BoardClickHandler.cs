using UnityEngine;
using UnityEngine.EventSystems;

public class BoardClickHandler : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private BoardBackground boardBackground; // 关联棋盘背景
    [SerializeField] private GameManager gameManager; // 关联游戏管理器

    private RectTransform boardRect;
    private float cellWidth;
    private float cellHeight;

    void Start()
    {
        int boardSize = GameSettings.Instance.BoardSize;
        boardRect = GetComponent<RectTransform>();
        // 从棋盘背景获取格子尺寸
        cellWidth = boardBackground.boardWidth / boardSize;
        cellHeight = boardBackground.boardHeight / boardSize;
    }

    // 处理UI点击事件（IPointerClickHandler接口）
    public void OnPointerClick(PointerEventData eventData)
    {
        int boardSize = GameSettings.Instance.BoardSize;
        // 将点击位置转换为棋盘本地坐标
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            boardRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPos))
        {
            // 计算点击的格子坐标（row, col）
            int col = Mathf.Clamp(Mathf.FloorToInt((localPos.x + boardBackground.boardWidth / 2) / cellWidth), 0, boardSize - 1);
            int row = Mathf.Clamp(Mathf.FloorToInt((boardBackground.boardHeight / 2 - localPos.y) / cellHeight), 0, boardSize - 1);

            // Debug.Log($"点击了棋盘位置：行 = {row}，列 = {col}");
            // 调用GameManager处理落子
            gameManager.MakeMove(row, col);
        }
    }
}