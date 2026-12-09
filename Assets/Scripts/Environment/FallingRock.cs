using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FallingRock : MonoBehaviour
{
    [SerializeField] private float maxLifetime = 10f;

    private Rigidbody rb;
    private float disableTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
    }

    private void OnEnable()
    {
        // Reset physics state each time ObjectPooler.Instance.Get() reactivates this rock
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        disableTimer = maxLifetime;
    }

    private void Update()
    {
        disableTimer -= Time.deltaTime;
        if (disableTimer <= 0f)
        {
            ReturnToPool();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Optionally deal damage or return to pool on impact:
        // ReturnToPool();
    }

    public void ReturnToPool()
    {
        // ObjectPooler.Get() checks !obj.activeInHierarchy to reuse pooled objects
        gameObject.SetActive(false);
    }
}
