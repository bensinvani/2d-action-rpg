using UnityEngine;

public class SkillObject_Base : MonoBehaviour
{
    [SerializeField] protected LayerMask whatIsEnemy;
    [SerializeField] protected Transform targetCheck;
    [SerializeField] protected float checkRadius;

    protected Entity_Stats playerStats;
    protected DamageScaleData damageScaleData;

    protected void DamageEnemiesInRadius(Transform t, float radius)
    {
        foreach(var target in EnemiesAround(t,radius))
        {
            IDamgable damagable = target.GetComponent<IDamgable>();

            if(damagable == null)
                continue;

            ElementalEffectData effectData = new ElementalEffectData(playerStats, damageScaleData);

            float physicalDamage = playerStats.GetPhysicalDamage(out bool isCritical, damageScaleData.phyiscal);
            float elementalDamage = playerStats.GetElementalDamage(out ElementType element, damageScaleData.elemental);

            damagable.TakeDamage(physicalDamage, elementalDamage, element, transform);

            if(element != ElementType.None)
                target.GetComponent<Entity_StatusHandler>().ApplayStatusEffect(element, effectData);
        }
    }

    protected Transform FindClosestTarget()
    {
        Transform target = null;
        float closestDistance = Mathf.Infinity;

        foreach (var enemy in EnemiesAround(targetCheck, 10))
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < closestDistance)
            {
                target = enemy.transform;
                closestDistance = distance;
            }
        }
        return target;
    }

    protected Collider2D[] EnemiesAround(Transform t, float radius)
    {
        return Physics2D.OverlapCircleAll(t.position, radius, whatIsEnemy);
    }

    private void OnDrawGizmos()
    {
        if (targetCheck == null)
            targetCheck = transform;

        Gizmos.DrawWireSphere(targetCheck.position, checkRadius);
    }
}
