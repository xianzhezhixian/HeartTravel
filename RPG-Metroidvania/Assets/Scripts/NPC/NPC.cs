using System.Xml.Linq;
using UnityEngine;

public class NPC : Entity
{
    public NPCData npcData;
    public NPCStateMachine stateMachine { get; private set; }
    public NPCState talkState { get; protected set; }
    public NPCState idleState { get; protected set; }


    public override void Die()
    {
        Debug.Log("NPC ²»ÄÜ±»É±ËÀ");
    }

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new NPCStateMachine();
    }

    protected override void Start()
    {
        base.Start();

    }

    protected override void Update()
    {
        base.Update();
        stateMachine?.currentState?.Update();
    }

    public virtual void Interact(Player player)
    {
        stateMachine?.currentState?.Interact(player);
    }
}