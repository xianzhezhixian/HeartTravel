using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
//Linq（Language Integrated Query，语言集成查询）是.NET框架提供的一组功能，
//允许开发者以统一的方式查询和操作不同的数据源

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;

    [SerializeField] private string fileName;
    [SerializeField] private bool encryptData;

    public GameData gameData { get; private set; }
    private List<ISaveManager> saveManagers;
    private FileDataHandler dataHandler;

    [ContextMenu("Delete Save File")]
    public void DeleteSaveData()
    {
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName,encryptData);
        dataHandler.Delete();
    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            // 注册场景加载事件
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, encryptData);

        // 延迟查找，确保场景稳定
        StartCoroutine(InitializeSaveManagers());
    }

    private void OnDestroy()
    {
        // 取消注册，避免内存泄漏
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // 场景加载完成后自动调用
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"[SaveManager] 场景加载完成: {scene.name}");

        // 只有加载游戏场景时才自动加载存档
        if (scene.name == "MainScene")  // 或者你的游戏场景名
        {
            // 延迟一帧，确保所有对象的 Start 都执行完毕
            StartCoroutine(DelayedLoadGame());
        }
    }

    private IEnumerator DelayedLoadGame()
    {
        yield return null;  // 等一帧
        yield return null;  // 再等一帧，确保完全就绪

        Debug.Log("[SaveManager] 延迟加载存档...");
        LoadGame();
    }

    private IEnumerator InitializeSaveManagers()
    {
        yield return null; // 等一帧
        saveManagers = FindAllSaveManagers();
        LoadGame();
    }


    public void NewGame()
    {
        gameData = new GameData();
    }
    public void LoadGame()
    {
        Debug.Log($"[SaveManager] LoadGame 被调用 | scene={gameObject.scene.name}");

        // 【关键】重新查找，确保获取当前场景的所有管理器
        saveManagers = FindAllSaveManagers();
        Debug.Log($"[SaveManager] 找到 {saveManagers.Count} 个 ISaveManager");

        gameData = dataHandler.Load();

        if (gameData == null)
        {
            Debug.LogWarning($"[SaveManager] 存档不存在，创建新数据");
            NewGame();
            return;
        }

        Debug.Log($"[SaveManager] 存档读取成功 | inventory条目数={gameData.inventory?.Count ?? 0}");

        foreach (var mgr in saveManagers)
        {
            Debug.Log($"[SaveManager] 调用 {mgr.GetType().Name}.LoadData");
            mgr.LoadData(gameData);
        }

        StartCoroutine(PostLoadRefresh());
    }


    private IEnumerator PostLoadRefresh()
    {
        yield return null;      // 等一帧
        yield return null;      // 再等一帧

        if (Inventory.instance != null)
        {
            Inventory.instance.RefreshUI();
        }
    }

    public void SaveGame()
    {
        Debug.Log($"[SaveManager] SaveGame 被调用 | 堆栈追踪:\n{System.Environment.StackTrace}");
        foreach (ISaveManager saveManager in saveManagers)
        {
            saveManager.SaveData(gameData);
        }

        dataHandler.Save(gameData);;
    }
    //这个方法在Unity应用程序退出时会被自动调用
    //private void OnApplicationQuit()
    //{
    //    SaveGame();
    //}

    //场景中查找并返回所有实现了 ISaveManager 接口的 MonoBehaviour 组件
    private List<ISaveManager> FindAllSaveManagers()
    {
        List<ISaveManager> saveManagers = new List<ISaveManager>();
        MonoBehaviour[] allMonoBehaviours = Resources.FindObjectsOfTypeAll<MonoBehaviour>();

        foreach (MonoBehaviour mb in allMonoBehaviours)
        {
            // 确保对象确实在场景中且未被销毁
            if (mb is ISaveManager saveManager
                && mb.gameObject.scene.IsValid())
                //&& mb.gameObject.activeInHierarchy)  // 增加这行
            {
                saveManagers.Add(saveManager);
            }
        }
        return saveManagers;
    }


    public bool HasSaveData()
    {
        if(dataHandler.Load() != null)
        {
            return true;
        }
        return false;

    }
}
