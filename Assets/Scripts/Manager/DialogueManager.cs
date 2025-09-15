using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    // 公共静态属性，其他地方都通过 DialogueManager.instance 访问这个单例
    public static DialogueManager instance { get; private set; }

    #region 定义变量
    // 声明需要赋值的字段，并加上[SerializeField]以便在Inspector中显示
    [Header("DialogueManager Resource References")]
    //共通剧情文件
    [SerializeField] private TextAsset commonFile;
    // 一次对话信息
    [SerializeField] private GameObject dialogueData;

    //对话信息的所在范围
    public Transform dialogueTransform { get; private set; }
    #endregion

    #region 设置单例
    void Awake()
    {
        // 检查实例是否已经存在
        if (instance != null && instance != this)
        {
            // 如果已经存在一个实例，则销毁这个新创建的副本，确保只有一个实例存在。
            Destroy(gameObject);
        }
        else
        {
            // 如果不存在，则将自己设为实例，并标记为跨场景不销毁。
            instance = this;
            DontDestroyOnLoad(gameObject);

            // 在这里进行管理器的初始化（例如加载存档、初始化数据）
            InitializeGame();
        }
    }
    #endregion

    /// <summary>
    /// 初始化信息
    /// </summary>
    private void InitializeGame()
    {
        #region 初始化所需变量
        GameManager gameManager = GameManager.instance;

        SettingManager settingManager = gameManager.settingManager;
        settingManager.LoadSettingData();//读取设置信息

        SaveManager saveManager = gameManager.saveManager;
        SaveData saveData = saveManager.LoadData(settingManager.saveDataTotal);//读取存档

        dialogueTransform = GameObject.FindWithTag("DialogueContent").transform;
        #endregion

        //当前玩家的进度处于第1~5天
        if (saveData.day > 0 && saveData.day < 6)
        {
            LoadTodayFirstMeg();
        }
    }

    /// <summary>
    /// 读取今天的第一条对话（用在第1~5天）
    /// </summary>
    private void LoadTodayFirstMeg()
    {
        Unitity.DeleteChildren(dialogueTransform.gameObject);
        string[] textLines = commonFile.text.Split('\n');
        for (int i = 1; i < textLines.Length - 1; i++)
        {
            GameObject dialogueDataClone = Instantiate(dialogueData, dialogueTransform);

        }
    }
}