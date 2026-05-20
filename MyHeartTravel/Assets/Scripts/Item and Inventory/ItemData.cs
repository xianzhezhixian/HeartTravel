using System.Text;
using UnityEngine;


#if UNITY_EDITOR
using UnityEditor;
#endif

public enum ItemType
{
    Weapon,
    QuestItem
}

[CreateAssetMenu(fileName = "New Item Data", menuName = "Data/Item")]
public class ItemData : ScriptableObject
{
    public ItemType itemType;
    public string itemName;
    public Sprite itemIcon;
    public string itemId;
    [TextArea]
    public string introduceDescription;

    protected StringBuilder sb  = new StringBuilder();
    //每当你在Unity编辑器中修改了与这个脚本关联的对象的任何字段，这个方法就会被调用。
    private void OnValidate()
    {
        //#if UNITY_EDITOR。这部分代码是一个条件编译指令，它告诉编译器只有在Unity编辑器环境中才编译这段代码
#if UNITY_EDITOR
        //获取资源路径
        string path = AssetDatabase.GetAssetPath(this);
        //将资源路径转换为一个全局唯一标识符（GUID）。
        itemId = AssetDatabase.AssetPathToGUID(path);
#endif
    }

    public virtual string GetDescription()
    {
        return "";
    }
}
