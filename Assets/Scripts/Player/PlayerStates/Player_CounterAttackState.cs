using UnityEngine;

public class Player_CounterAttackState : PlayerState
{
    private Player_Combat combat;
    private bool counterd;
    public Player_CounterAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        combat = player.GetComponent<Player_Combat>();
    }

    public override void Enter()
    {
        base.Enter();

        stateTimer = combat.GetCounterRecoveryDuration();
        counterd = combat.CounterAttackPreformed();

        anim.SetBool("counterAttackPreformed", counterd);
    }

    public override void Update()
    {
        base.Update();
        player.SetVelocity(0, rb.linearVelocity.y);


        if (triggerCalled)
            stateMachine.ChangeState(player.idleState);

        if (stateTimer < 0 &&  !counterd)
            stateMachine.ChangeState(player.idleState);
    }
}
