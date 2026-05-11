using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC_Meow : NPC
{

    //public MeowIdleState idleState;
    //public MeowTalkState talkState;
    protected override void Awake()
    {
        base.Awake();
        idleState = new MeowIdleState(this, stateMachine,"Idle");
        talkState = new MeowTalkState(this, stateMachine, "Talk");
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();
    }
}
