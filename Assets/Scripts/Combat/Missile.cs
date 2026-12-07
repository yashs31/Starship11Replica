using UnityEngine;

public class Missile : Projectile
{
    [Header("Missile")]
    [SerializeField] private float acceleration = 15f;
    [SerializeField] private float maxSpeed = 40f;
    protected override void Move()
    {
        speed = Mathf.Min(maxSpeed, speed + acceleration * Time.fixedDeltaTime);
        base.Move();
    }
}
