using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class OptionsMenu : MonoBehaviour
{
    [Header("UI元素")]
    [SerializeField] private Slider boardSizeSlider;
    [SerializeField] private Slider winConditionSlider;
    [SerializeField] private Text boardSizeText;
    [SerializeField] private Text winConditionText;
    [SerializeField] private Button startButton;

    [Header("设置范围")]
    [SerializeField] private int minBoardSize = 3;
    [SerializeField] private int maxBoardSize = 10;
    [SerializeField] private int minWinCondition = 3;

    private int currentBoardSize;
    private int currentWinCondition;

    private void Start()
    {
        // 初始化滑块范围
        boardSizeSlider.minValue = minBoardSize;
        boardSizeSlider.maxValue = maxBoardSize;
        boardSizeSlider.wholeNumbers = true;

        // 从游戏设置加载默认值
        currentBoardSize = GameSettings.Instance.BoardSize;
        currentWinCondition = GameSettings.Instance.WinCondition;

        // 设置滑块初始值
        boardSizeSlider.value = currentBoardSize;
        UpdateWinConditionSliderRange();
        winConditionSlider.value = currentWinCondition;

        // 更新显示文本
        UpdateBoardSizeText();
        UpdateWinConditionText();

        // 添加事件监听
        boardSizeSlider.onValueChanged.AddListener(OnBoardSizeChanged);
        winConditionSlider.onValueChanged.AddListener(OnWinConditionChanged);
        startButton.onClick.AddListener(StartGame);
    }

    // 当棋盘大小改变时调用
    private void OnBoardSizeChanged(float value)
    {
        currentBoardSize = Mathf.RoundToInt(value);
        UpdateBoardSizeText();
        UpdateWinConditionSliderRange();

        // 确保获胜条件不大于棋盘大小
        if (currentWinCondition > currentBoardSize)
        {
            currentWinCondition = currentBoardSize;
            winConditionSlider.value = currentWinCondition;
            UpdateWinConditionText();
        }
    }

    // 当获胜条件改变时调用
    private void OnWinConditionChanged(float value)
    {
        currentWinCondition = Mathf.RoundToInt(value);
        UpdateWinConditionText();
    }

    // 更新棋盘大小显示文本
    private void UpdateBoardSizeText()
    {
        boardSizeText.text = $"棋盘大小: {currentBoardSize}x{currentBoardSize}";
    }

    // 更新获胜条件显示文本
    private void UpdateWinConditionText()
    {
        winConditionText.text = $"连成 {currentWinCondition} 个获胜";
    }

    // 更新获胜条件滑块的范围
    private void UpdateWinConditionSliderRange()
    {
        winConditionSlider.minValue = minWinCondition;
        winConditionSlider.maxValue = currentBoardSize;
        winConditionSlider.wholeNumbers = true;
    }

    // 开始游戏
    private void StartGame()
    {
        // 保存设置
        GameSettings.Instance.BoardSize = currentBoardSize;
        GameSettings.Instance.WinCondition = currentWinCondition;

        // 加载游戏场景
        SceneManager.LoadScene("GameScene", LoadSceneMode.Single);
    }
}
