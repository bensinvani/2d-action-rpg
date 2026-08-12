using UnityEngine;

public class Enemy_DeadState : EnemyState
{
    private Collider2D col;
    private Enemy_VFX vfx;
    public Enemy_DeadState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
        col = enemy.GetComponent<Collider2D>();
        vfx = enemy.GetComponent<Enemy_VFX>();
    }

    public override void Enter()
    {
        base.Enter();

        if (vfx != null)
            vfx.EnableAttackAlert(false);

        col.enabled = false;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;

        stateMachine.SwitchOffStateMachine();
    }
}
