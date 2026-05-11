public abstract class NPCState
{
    protected NPC npc;
    protected NPCStateMachine stateMachine;
    protected string animBoolName;

    public NPCState(NPC npc, NPCStateMachine stateMachine, string animBoolName)
    {
        this.npc = npc;
        this.stateMachine = stateMachine;
        this.animBoolName = animBoolName;
    }

    public virtual void Enter() => npc.anim.SetBool(animBoolName, true);
    public virtual void Exit() => npc.anim.SetBool(animBoolName, false);
    public virtual void Update() { }
    public virtual void Interact(Player player) { }
}