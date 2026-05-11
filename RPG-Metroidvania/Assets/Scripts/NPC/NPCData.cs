using UnityEngine;

[CreateAssetMenu(menuName = "Data/NPC Data")]
public class NPCData : ScriptableObject
{
    public string npcName;
    public Sprite portrait;

    [Header("对话节点")]
    public DialogueNode[] dialogueNodes;
    public int startNodeIndex = 0;


    public NPCState defaultState;
}