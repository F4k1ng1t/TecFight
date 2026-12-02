using UnityEngine;

[RequireComponent(typeof(FighterStateMachine))]
[RequireComponent(typeof(FighterPhysics))]
public class HitPauseHandler : MonoBehaviour
{
    [SerializeField] private int defaultHitpauseFrames = 0;

    private FighterStateMachine fsm;
    private FighterPhysics physics;

    private int remainingFrames;

    private Vector3 previousVelocity;
    private Vector3 knockback;

    private bool previousGravity;
    private bool previousAirMovement;
    private bool isVictim;

    public bool IsPaused => remainingFrames > 0;

    private void Awake()
    {
        fsm = GetComponent<FighterStateMachine>();
        physics = GetComponent<FighterPhysics>();
    }

    public void PauseAttacker()
    {
        BeginPause(defaultHitpauseFrames, false, Vector3.zero);
    }

    public void PauseVictim(Vector3 kb)
    {
        BeginPause(defaultHitpauseFrames, true, kb);
    }

    private void BeginPause(int frames, bool victim, Vector3 kb)
    {
        if (!IsPaused)
        {
            previousVelocity = physics.Velocity;
            previousGravity = physics.useGravity;
            previousAirMovement = fsm.airMovementEnabled;
        }

        if (!IsPaused || victim)
        {
            isVictim = victim;
            knockback = kb;
        }

        remainingFrames = Mathf.Max(remainingFrames, Mathf.Max(1, frames));

        fsm.animator.PauseAnimation();
        physics.useGravity = false;
        fsm.airMovementEnabled = false;
        physics.ClearVelocity();
    }

    public void Tick()
    {
        if (!IsPaused)
            return;

        physics.ClearVelocity();
        remainingFrames--;

        if (remainingFrames <= 0)
            EndPause();
    }

    private void EndPause()
    {
        fsm.animator.UnpauseAnimation();

        physics.useGravity = previousGravity;
        fsm.airMovementEnabled = previousAirMovement;

        if (isVictim)
        {
            fsm.SetState(new HitStunState(knockback));
        }
        else
        {
            physics.SetVelocity(previousVelocity);
        }
    }
}