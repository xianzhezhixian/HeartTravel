using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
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
        if (instance != null)
            Destroy(instance.gameObject);
        else
            instance = this;
    }
    private void Start()
    {
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName,encryptData);
        saveManagers = FindAllSaveManagers();
        //执行顺序问题，修改成LoadGame()设置为Start后一帧执行
        StartCoroutine(DelayedLoadGame());
    }
    private IEnumerator DelayedLoadGame()
    {
        // 等待一帧，确保所有脚本的 Start() 都执行完毕
        yield return null;

        LoadGame();
    }

    public void NewGame()
    {
        gameData = new GameData();
    }
    public void LoadGame()
    {
        gameData = dataHandler.Load();
        if(this.gameData == null)
        {
            NewGame();
        }

        foreach (ISaveManager saveManager in saveManagers)
        {
            saveManager.LoadData(gameData);
        }
    }
    public void SaveGame()
    {
        foreach(ISaveManager saveManager in saveManagers)
        {
            saveManager.SaveData(gameData);
        }

        dataHandler.Save(gameData);;
    }
    //这个方法在Unity应用程序退出时会被自动调用
    private void OnApplicationQuit()
    {
        SaveGame();
    }

    //场景中查找并返回所有实现了 ISaveManager 接口的 MonoBehaviour 组件
    private List<ISaveManager> FindAllSaveManagers()
    {
        List<ISaveManager> saveManagers = new List<ISaveManager>();

        //  1. 找所有 MonoBehaviour（包括未激活）
        MonoBehaviour[] allMonoBehaviours = Resources.FindObjectsOfTypeAll<MonoBehaviour>();

        foreach (MonoBehaviour mb in allMonoBehaviours)
        {
            //  必须是 ISaveManager
            //  必须是场景中的对象（不是预制体）
            if (mb is ISaveManager saveManager && mb.gameObject.scene.IsValid())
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
