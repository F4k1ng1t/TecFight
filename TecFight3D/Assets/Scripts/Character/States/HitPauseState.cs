using UnityEngine;

public class HitPauseState : IFighterState
{
    int hitpauseFrames = 10;
    int duration = 0;
    FighterStateMachine fsm;
    Vector3 knockback;
    Vector3 prevVelocity;
    bool Hitter;

    public bool AllowGroundedTransitions => false;

    public HitPauseState(Vector3 v)
    {
        prevVelocity = v;
    }
    public HitPauseState(Vector3 v, Vector3 kbv, bool hitter)
    {
        if (hitter)
        {
            prevVelocity = v;
        }
        else
        {
            knockback = kbv;
        }
        Hitter = hitter;
    }
    public void Enter(FighterStateMachine f)
    {
        fsm = f;
    }
    public void Exit()
    {
        MakeKinematic(false);
    }
    public void FixedUpdate()
    {
        duration++;
        MakeKinematic(true);
        if (duration >= hitpauseFrames)
        {
            
            if (!Hitter)
            {
                fsm.SetState(new HitStunState(knockback));
            }
            else
            {
                fsm.physics.SetVelocity(prevVelocity);
            }
                return;
        }
    }
    public void MakeKinematic(bool b)
    {
        if (b)
        {
            fsm.animator.UnpauseAnimation();
            fsm.physics.useGravity = true;
            fsm.airMovementEnabled = true;
        }
        else
        {
            fsm.animator.PauseAnimation();
            fsm.physics.useGravity = false;
            fsm.airMovementEnabled = false;
            fsm.physics.ClearVelocity();
        }
        
    }
    public void Update()
    {

    }
}
