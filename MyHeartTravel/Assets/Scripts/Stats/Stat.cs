using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Stat
{
    [SerializeField] private int baseValue;

    public List<int> modifiers;//修改器

    public System.Action<int, int> onValueChanged;
    public int GetValue()
    {
        int finalValue = baseValue;
        foreach (int modifier in modifiers)
        {
            finalValue += modifier;
        }
        return finalValue;
    }

    public void SetDefaltValue(int _value)
    {
        int oldValue = GetValue();
        baseValue = _value;
        int newValue = GetValue();

        if (onValueChanged != null)
            onValueChanged(oldValue, newValue);
    }
    public void AddModifier(int _modifier)
    {
        int oldValue = GetValue();
        modifiers.Add(_modifier);
        int newValue = GetValue();

        // 触发事件
        if (onValueChanged != null)
            onValueChanged(oldValue, newValue);
    }

    public void RemoveModifier(int _modifier)
    {
        int oldValue = GetValue();
        modifiers.Remove(_modifier);
        int newValue = GetValue();

        //  触发事件
        if (onValueChanged != null)
            onValueChanged(oldValue, newValue);
    }

}
