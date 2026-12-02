using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(HitPauseHandler))]
public class KnockbackHandler : MonoBehaviour
{
    const float knockbackDecay = 0.9f;

    [SerializeField] private float totalHealth = 100;
    [SerializeField] private float damage = 0;
    [SerializeField] private AudioClip hitSound;

    private Image healthSlider;
    private FighterStateMachine fsm;
    private HitPauseHandler hitPause;

    private float lastHitboxTimestamp = float.NegativeInfinity;

    private void Start()
    {
        fsm = GetComponent<FighterStateMachine>();
        hitPause = GetComponent<HitPauseHandler>();
    }

    public void SetHealthBar(Image healthBar)
    {
        healthSlider = healthBar;

        if (healthSlider != null)
            healthSlider.fillAmount = damage / totalHealth;
    }

    public void OnHit(Vector3 knockback, float deltDamage, float timeStamp, float scaling, FighterStateMachine attacker = null)
    {
        if (timeStamp <= lastHitboxTimestamp)
            return;

        if (fsm.isDodging)
            return;

        lastHitboxTimestamp = timeStamp;

        if (fsm.isSheilding)
        {
            fsm.sheildHealth -= deltDamage;
            return;
        }

        fsm.fighterAudio.PlayOneShot(hitSound);
        fsm.onDamageTaken.Invoke(deltDamage);

        damage += deltDamage;

        float knockbackStrength = knockback.magnitude + (2 * (scaling * damage));
        Vector3 knockbackVelocity = knockback.normalized * knockbackStrength;

        hitPause.PauseVictim(knockbackVelocity);

        if (attacker != null && attacker != fsm)
            attacker.hitPause.PauseAttacker();

        if (healthSlider != null)
            healthSlider.fillAmount = damage / totalHealth;
    }

    public void TakeDamage(float amount)
    {
        damage += amount;

        if (healthSlider != null)
            healthSlider.fillAmount = damage / totalHealth;
    }

    public void ResetDamage()
    {
        damage = 0f;

        if (healthSlider != null)
            healthSlider.fillAmount = damage / totalHealth;
    }
}