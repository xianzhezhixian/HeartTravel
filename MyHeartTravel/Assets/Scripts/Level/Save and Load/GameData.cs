using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData
{
    public int currency;

    public SerializableDictionary<string, bool> skillTree;
    public SerializableDictionary<string, int> inventory;
    public List<string> equipmentId;

    public SerializableDictionary<string, bool> checkpoints;
    public string closestCheckpointId;

    public float lostCurrencyX;
    public float lostCurrencyY;
    public int lostCurrencyAmount;

    public SerializableDictionary<string,float> volumeSettings;
    public SerializableDictionary<string, int> npcDialogueIndex;

    //武器池数据
    public List<string> unlockedWeaponIds = new List<string>();

    // 能量数据
    public int currentEnergy = 0;
    public int maxEnergy = 100;

    //本存档已获得的任务道具 ID
    public List<string> acquiredQuestItemIds = new List<string>();

    //拉杆状态（key = leverID, value = 是否开启）
    public SerializableDictionary<string, bool> leverStates = new SerializableDictionary<string, bool>();

    public GameData()
    {
        this.lostCurrencyX = 0;
        this.lostCurrencyY = 0;
        this.lostCurrencyAmount = 0;

        this.currency = 0;
        skillTree = new SerializableDictionary<string, bool>();
        inventory = new SerializableDictionary<string, int>();
        equipmentId = new List<string>();

        closestCheckpointId = string.Empty;
        checkpoints = new SerializableDictionary<string, bool>();

        volumeSettings = new SerializableDictionary<string, float>();
        npcDialogueIndex = new SerializableDictionary<string, int>();



        // 初始化武器池和能量
        unlockedWeaponIds = new List<string>();
        currentEnergy = 0;
        maxEnergy = 100;

        // 初始化
        acquiredQuestItemIds = new List<string>();


    }
}
