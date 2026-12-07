using UnityEngine;

public class BreakableWall : BreakableItemBase
{
    [SerializeField] private GameObject breakVfxPrefab;

    protected override void Break()
    {
        if (breakVfxPrefab != null)
            Instantiate(breakVfxPrefab, transform.position, Quaternion.identity);
        base.Break();
    }
}
