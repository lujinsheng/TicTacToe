using UnityEngine;

public class GameSettings : MonoBehaviour
{
    // 单例实例
    public static GameSettings Instance;

    // 默认设置
    [Header("默认设置")]
    [SerializeField] private int defaultBoardSize = 3;
    [SerializeField] private int defaultWinCondition = 3;

    // 当前设置
    public int BoardSize { get; set; }
    public int WinCondition { get; set; }

    private void Awake()
    {
        // 确保只有一个GameSettings实例
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // 初始化默认设置
            BoardSize = defaultBoardSize;
            WinCondition = defaultWinCondition;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
