using System;

[Serializable]
public class InventoryItem
{
    public ItemData data;
    public int stackSize;//堆叠信息
    public InventoryItem(ItemData _newItemData)
    {
        data = _newItemData;
        AddStack();
    }
    //增加堆叠数量
    public void AddStack() => stackSize++;

    //减少堆叠数量
    public void RemoveStack() => stackSize--;
}
