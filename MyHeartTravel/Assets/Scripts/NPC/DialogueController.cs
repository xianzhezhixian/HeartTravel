using UnityEngine;

public class DialogueController : MonoBehaviour
{
    private NPC npc;
    private bool isPlayerInRange;

    private void Awake()
    {
        npc = GetComponent<NPC>();
    }
    private void Update()
    {
        if (DialogueManager.instance.IsDialogueActive())
            return;

        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            // 显示对话
            DialogueManager.instance.ShowDialogue(npc.npcData);

            // 切换到谈话状态
            npc.stateMachine.ChangeState(npc.talkState);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponent<Player>())
            return;

        isPlayerInRange = true;
        DialogueManager.instance.ShowKeyPrompt();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.GetComponent<Player>())
            return;

        isPlayerInRange = false;
        DialogueManager.instance.HideKeyPrompt();
    }

    public bool IsPlayerInRange()
    {
        return isPlayerInRange;
    }
}