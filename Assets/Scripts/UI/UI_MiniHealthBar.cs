using UnityEngine;

public class UI_MiniHealthBar : MonoBehaviour
{
    private Entity entity;

    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    private void OnEnable()
    {
        if (entity == null)
            return;

        entity.OnFlipped += HandleFlip;
        entity.onEnemyDeath += HandleDeath;
    }

    private void OnDisable()
    {
        if (entity == null)
            return;

        entity.OnFlipped -= HandleFlip;
        entity.onEnemyDeath -= HandleDeath;
    }

    private void HandleFlip() => transform.rotation = Quaternion.identity;

    private void HandleDeath() => Destroy(gameObject);
}
