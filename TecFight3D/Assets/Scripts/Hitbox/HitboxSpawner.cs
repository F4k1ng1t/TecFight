using UnityEngine;
using System.Collections;

public class HitboxSpawner : MonoBehaviour
{
    [SerializeField] Transform[] parentBones;
    [SerializeField] LayerMask targetLayer;

    private FighterStateMachine fsm;
    private bool drawGizmo = false;
    private Hitbox activeHitbox;
    private float attachmentDamageScaling = 1;
    private float attachmentSizeScaling = 1;
    private AttackType attachmentAffectsMove = AttackType.special;

    private void Start()
    {
        fsm = transform.root.gameObject.GetComponent<FighterStateMachine>();
    }

    private void OnDrawGizmos()
    {
        if (!drawGizmo)
            return;

        drawGizmo = false;

        Vector3 point1 = parentBones[activeHitbox.bindingIndex].position + (Vector3.up * activeHitbox.offset.y) + (Vector3.right * activeHitbox.offset.x * fsm.direction * -1);
        Vector3 point2 = point1 + parentBones[activeHitbox.bindingIndex].rotation * Vector3.up * activeHitbox.height;

        DebugDrawCapsule(point1, point2, activeHitbox.radius, parentBones[activeHitbox.bindingIndex].rotation);
    }

    public void SpawnHitbox(Hitbox hitbox)
    {
        if (hitbox.AttackSound)
            fsm.fighterAudio.PlayOneShot(hitbox.AttackSound);

        StartCoroutine(Hitbox(hitbox));
    }

    private IEnumerator Hitbox(Hitbox hitbox)
    {
        float startTime = Time.time;
        int elapsedFrames = 0;

        activeHitbox = hitbox;

        float radiusScaler = 1;
        float damageScaler = 1;

        if (hitbox.attackType == attachmentAffectsMove)
        {
            radiusScaler = attachmentSizeScaling;
            damageScaler = attachmentDamageScaling;
        }

        while (elapsedFrames < hitbox.activeFrames)
        {
            if (fsm.hitPause.IsPaused)
            {
                yield return new WaitForFixedUpdate();
                continue;
            }

            drawGizmo = true;

            Transform bone = parentBones[hitbox.bindingIndex];

            Vector3 point1 = bone.position + (Vector3.up * hitbox.offset.y) + (Vector3.right * hitbox.offset.x * fsm.direction * -1);
            Vector3 point2 = point1 + bone.rotation * Vector3.up * hitbox.height;

            Collider[] hitHurtboxes = Physics.OverlapCapsule(point1, point2, hitbox.radius * radiusScaler, targetLayer, QueryTriggerInteraction.Collide);

            foreach (Collider hurtbox in hitHurtboxes)
            {
                if (hurtbox.transform.root == transform.root)
                    continue;

                FighterStateMachine enemy = hurtbox.transform.root.GetComponent<FighterStateMachine>();

                if (enemy == null)
                    continue;

                if (hitbox.grab)
                {
                    GrabInteraction grabInteraction = GetComponentInParent<GrabInteraction>();

                    if (grabInteraction != null)
                        grabInteraction.StartGrab(enemy);
                }
                else
                {
                    KnockbackHandler enemyKnockback = enemy.GetComponent<KnockbackHandler>();

                    if (enemyKnockback == null)
                        continue;

                    float knockbackX = hitbox.knockback * Mathf.Sin(Mathf.Deg2Rad * hitbox.sendAngle) * fsm.direction * damageScaler;
                    float knockbackY = hitbox.knockback * Mathf.Cos(Mathf.Deg2Rad * hitbox.sendAngle) * damageScaler;

                    Vector3 knockback = new Vector3(knockbackX, knockbackY, 0f);

                    enemyKnockback.OnHit(knockback, hitbox.damage * damageScaler, startTime, hitbox.scaling, fsm);
                }

                break;
            }

            elapsedFrames++;

            yield return new WaitForFixedUpdate();
        }
    }

    private void DebugDrawCapsule(Vector3 point1, Vector3 point2, float radius, Quaternion rotation)
    {
        Gizmos.DrawWireSphere(point1, radius);
        Gizmos.DrawWireSphere(point2, radius);

        Gizmos.DrawLine(point1 + (rotation * Vector3.right * radius), point2 + (rotation * Vector3.right * radius));
        Gizmos.DrawLine(point1 - (rotation * Vector3.right * radius), point2 - (rotation * Vector3.right * radius));
        Gizmos.DrawLine(point1 + (rotation * Vector3.up * radius), point2 + (rotation * Vector3.up * radius));
        Gizmos.DrawLine(point1 - (rotation * Vector3.up * radius), point2 - (rotation * Vector3.up * radius));
    }

    public void SetAttachment(AttackType AffectedType, float damageScaling, float hitboxScaling)
    {
        attachmentAffectsMove = AffectedType;
        attachmentDamageScaling = damageScaling;
        attachmentSizeScaling = hitboxScaling;
    }
}