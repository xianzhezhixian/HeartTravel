using System;
using UnityEngine;

[Serializable]
public class DialogueNode
{
    public string speakerName;
    public string text;

    [Header("分支选项")]
    public DialogueOption[] options;

    [Header("下一句（如果没有选项）")]
    public int nextNodeIndex = -1;
}

[Serializable]
public class DialogueOption
{
    public string optionText;
    public int targetNodeIndex;
}