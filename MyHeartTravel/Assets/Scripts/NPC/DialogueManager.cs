using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance;
    [SerializeField] private UI ui;
    [Header("对话UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Image portraitImage;

    [Header("按键提示UI")]
    [SerializeField] private GameObject keyPromptPanel;

    [Header("分支选项UI")]
    [SerializeField] private Transform optionsParent;
    [SerializeField] private GameObject optionButtonPrefab;

    private bool justOpenedDialogue = false;
    private NPCData currentNPC;
    private int currentNodeIndex;
    private List<GameObject> currentButtons = new List<GameObject>();


    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        dialoguePanel.SetActive(false);
        keyPromptPanel.SetActive(false);
    }

    public void ShowDialogue(NPCData data)
    {
        GameManager.instance.SetPlayerControl(false);
        ui.UnlockCursor();
        currentNPC = data;
        currentNodeIndex = data.startNodeIndex;

        dialoguePanel.SetActive(true);
        ShowCurrentNode();
        // 隐藏按键提示
        keyPromptPanel.SetActive(false);
        justOpenedDialogue = true;
    }

    private void ShowCurrentNode()
    {
        // 清除之前的选项按钮
        ClearOptions();

        DialogueNode node = currentNPC.dialogueNodes[currentNodeIndex];

        nameText.text = node.speakerName;
        dialogueText.text = node.text;
        portraitImage.sprite = currentNPC.portrait;


        // 如果有分支选项，显示选项按钮
        if (node.options != null && node.options.Length > 0)
        {
            foreach (DialogueOption option in node.options)
            {
                GameObject buttonObj = Instantiate(optionButtonPrefab, optionsParent);

                // 确保按钮是激活的
                buttonObj.SetActive(true);

                // 设置按钮文本
                TextMeshProUGUI buttonText = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
                buttonText.text = option.optionText;

                // 添加点击事件
                int targetIndex = option.targetNodeIndex;
                buttonObj.GetComponent<Button>().onClick.AddListener(() => OnOptionSelected(targetIndex));

                currentButtons.Add(buttonObj);
            }
        }
    }

    private void ClearOptions()
    {
        foreach (GameObject button in currentButtons)
        {
            Destroy(button);
        }
        currentButtons.Clear();
    }

    private void OnOptionSelected(int targetNodeIndex)
    {
        if (targetNodeIndex == -1)
        {
            CloseDialogue();
        }
        else
        {
            currentNodeIndex = targetNodeIndex;
            ShowCurrentNode();
        }
    }


    public void NextLine()
    {
        DialogueNode currentNode = currentNPC.dialogueNodes[currentNodeIndex];

        // 如果有选项，不能按E继续
        if (currentNode.options != null && currentNode.options.Length > 0)
            return;

        // 如果没有选项，但有下一句
        if (currentNode.nextNodeIndex != -1)
        {
            currentNodeIndex = currentNode.nextNodeIndex;
            ShowCurrentNode();
        }
        else
        {
            CloseDialogue();
        }
    }

    private void CloseDialogue()
    {
        ui.LockCursor();
        ClearOptions();
        dialoguePanel.SetActive(false);
        currentNPC = null;
        GameManager.instance.SetPlayerControl(true);
    }

    // 显示按键提示
    public void ShowKeyPrompt()
    {
        keyPromptPanel.SetActive(true);
    }

    // 隐藏按键提示
    public void HideKeyPrompt()
    {
        keyPromptPanel.SetActive(false);
    }

    private void Update()
    {
        if (!dialoguePanel.activeSelf)
            return;

        if (justOpenedDialogue)
        {
            justOpenedDialogue = false;
            return;
        }

        DialogueNode currentNode = currentNPC.dialogueNodes[currentNodeIndex];

        // 如果有选项，不处理E键
        if (currentNode.options != null && currentNode.options.Length > 0)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            NextLine();
        }
    }

    public bool IsDialogueActive()
    {
        return dialoguePanel.activeSelf;
    }
}