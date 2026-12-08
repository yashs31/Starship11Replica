using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Movement Config")]
    [SerializeField] float thrustSpeed = 100f;
    [SerializeField] float rotationSpeed = 90f;

    [Header("SFX")]
    [SerializeField] private AudioClip thrustSFX;
    [SerializeField] private AudioClip crashSFX;

    [Header("Joystick Settings")]
    [SerializeField, Range(0.1f, 3f)] float joystickSensitivity = 1f;
    [SerializeField, Range(0f, 0.3f)] float joystickDeadzone = 0.05f;
    [SerializeField, Range(0.5f, 3f)] float responseExponent = 1.5f; // 1 = linear, >1 = finer small 

    [Header("Fuel")]
    [SerializeField] private FuelSystem fuelSystem;
    [SerializeField] private float fuelBurnRate = 10f; // Units per second

    [Header("Weapons")]
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform firePoint;

    private Vector2 moveInput;
    private bool isThrusting;
    private bool isDead;
    Rigidbody rb;
    AudioSource audioSource;
    private void Awake()
    {
        
    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource= GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        UpdateMovement();
        UpdateRotation();
    }

    private void UpdateMovement()
    {
        if (isThrusting && fuelSystem.TryConsume(fuelBurnRate * Time.fixedDeltaTime))
        {
            rb.AddRelativeForce(Vector3.up * thrustSpeed * Time.fixedDeltaTime);
            if(!audioSource.isPlaying)
                audioSource.PlayOneShot(thrustSFX);
        }
    }
    private void UpdateRotation()
    {
        float absInput = Mathf.Abs(moveInput.x);
        if (absInput < joystickDeadzone) 
            return;

        // 1. Remap past deadzone so rotation starts smoothly at 0 instead of jumping
        float remapped = Mathf.InverseLerp(joystickDeadzone, 1f, absInput);

        // 2. Apply response curve (precision vs. snappiness)
        float curved = Mathf.Pow(remapped, responseExponent) * Mathf.Sign(moveInput.x);

        // 3. Apply sensitivity multiplier and base rotation speed
        float angle = -curved * joystickSensitivity * rotationSpeed * Time.fixedDeltaTime;
        Quaternion deltaRotation = Quaternion.Euler(0f, 0f, angle);
        rb.MoveRotation(rb.rotation * deltaRotation);

        ////dont let physics system take over rotation we need to manually rotate the player
        //float angle = -moveInput.x * rotationSpeed * Time.fixedDeltaTime;
        //Quaternion deltaRotation = Quaternion.Euler(0f, 0f, angle);
        //rb.MoveRotation(rb.rotation * deltaRotation);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out IInteractable interactable))
        {
            interactable.Interact(gameObject);
        }

        switch (other.gameObject.tag)
        {
            case "Hostile":
                StartDeathSequence();
                break;
        }

    }
    public void OnMove(InputAction.CallbackContext context)
    {
        if(isDead)
            return;
        if (context.canceled)
        {
            moveInput = Vector2.zero;
            return;
        }
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnThrust(InputAction.CallbackContext context)
    {
        if (isDead)
            return;
        if (context.performed)
            isThrusting = true;
        else if (context.canceled)
        {
            isThrusting = false;
            audioSource.Stop();
        }
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        if (isDead)
            return;
        if (context.performed)
            OnFireWeapon();
    }

    private void OnFireWeapon()
    {
        ObjectPooler.Instance.Get(projectilePrefab.gameObject, firePoint.position, firePoint.rotation);
    }

    private void StartDeathSequence()
    {
        isDead = true;
        audioSource.PlayOneShot(crashSFX);
        GameManager.Instance.RestartLevel();
    }
}
