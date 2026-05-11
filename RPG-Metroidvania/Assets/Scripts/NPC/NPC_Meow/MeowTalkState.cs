using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MeowTalkState : NPCState
{
    private NPC_Meow meow;
    private DialogueController dialogueController;
    public MeowTalkState(NPC npc, NPCStateMachine stateMachine, string animBoolName) : base(npc, stateMachine, animBoolName)
    {
        meow = npc as NPC_Meow;
        dialogueController = npc.GetComponent<DialogueController>();
    }

    public override void Enter()
    {
        base.Enter();
        npc.SetZeroVelocity();

        meow.anim.SetFloat("Chance",Random.Range(0,2));
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        // 如果对话结束了，回到Idle状态
        if (!DialogueManager.instance.IsDialogueActive())
        {
            // 如果玩家仍在范围内，重新显示按键提示
            if (dialogueController != null && dialogueController.IsPlayerInRange())
            {
                DialogueManager.instance.ShowKeyPrompt();
            }

            stateMachine.ChangeState(meow.idleState);
        }
    }
}
