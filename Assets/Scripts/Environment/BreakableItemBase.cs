using UnityEngine;

public class BreakableItemBase : MonoBehaviour, IDamageable
{
    [SerializeField] protected int hitsToBreak = 3;

    protected int remainingHits;

    protected virtual void Awake()
    {
        remainingHits = hitsToBreak;
    }

    public virtual void TakeDamage(int amount = 1)
    {
        if (remainingHits <= 0)
            return;

        remainingHits = Mathf.Max(0, remainingHits - amount);
        OnDamaged();

        if (remainingHits <= 0)
            Break();
    }

    protected virtual void OnDamaged() { }

    protected virtual void Break()
    {
        Destroy(gameObject);
    }
}
