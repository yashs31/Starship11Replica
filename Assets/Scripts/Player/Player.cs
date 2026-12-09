using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [Header("Channels")]
    [SerializeField] private GameEventChannelSO gameChannel;

    [Header("Movement Config")]
    [SerializeField] float thrustSpeed = 100f;
    [SerializeField] float rotationSpeed = 90f;

    [Header("Weak Point")]
    [SerializeField] private SphereCollider topCollider;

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

    [Header("SFX")]
    [SerializeField] private AudioClip thrustSFX;
    [SerializeField] private AudioClip crashSFX;

    [SerializeField] private AudioClip successSFX;

    [Header("VFX")]
    [SerializeField] ParticleSystem mainThrusterVFX;
    [SerializeField] ParticleSystem thrusterLeftVFX;
    [SerializeField] ParticleSystem thrusterRightVFX;
    [SerializeField] ParticleSystem deathVFX;
    [SerializeField] ParticleSystem successVFX;

    private Vector2 moveInput;
    private bool isThrusting;
    private bool isDead;
    Rigidbody rb;
    AudioSource audioSource;
    private float savedJoystickSensi;
    private void Awake()
    {
        
    }
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource= GetComponent<AudioSource>();
        savedJoystickSensi = PlayerPrefs.GetFloat(UniversalConstants.PlayerPrefsKeys.SensitivityKey, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        rb.angularVelocity = Vector3.zero;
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
            if(!mainThrusterVFX.isPlaying)
                mainThrusterVFX.Play();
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
        //float angle = -curved * joystickSensitivity * rotationSpeed * Time.fixedDeltaTime;
        float angle = -curved * savedJoystickSensi * rotationSpeed * Time.fixedDeltaTime;
        Quaternion deltaRotation = Quaternion.Euler(0f, 0f, angle);
        rb.MoveRotation(rb.rotation * deltaRotation);

        if (angle > 0)
        {
            if (!thrusterRightVFX.isPlaying)
            {
                thrusterRightVFX.Play();
                thrusterLeftVFX.Stop();
            }

        }
        else if (angle < 0)
        {
            if (!thrusterLeftVFX.isPlaying)
            {
                thrusterLeftVFX.Play();
                thrusterRightVFX.Stop();
            }
        }

        ////dont let physics system take over rotation we need to manually rotate the player
        //float angle = -moveInput.x * rotationSpeed * Time.fixedDeltaTime;
        //Quaternion deltaRotation = Quaternion.Euler(0f, 0f, angle);
        //rb.MoveRotation(rb.rotation * deltaRotation);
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
            mainThrusterVFX.Stop();
            thrusterLeftVFX.Stop();
            thrusterRightVFX.Stop();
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
        StopThrusters();

        if (crashSFX)
            audioSource.PlayOneShot(crashSFX);
        if (deathVFX)
            deathVFX.Play();
        gameChannel.RaisePlayerDied();
    }

    private void StopThrusters()
    {
        isThrusting = false;
        moveInput = Vector2.zero;
        audioSource.Stop();
        mainThrusterVFX.Stop();
        thrusterLeftVFX.Stop();
        thrusterRightVFX.Stop();
    }

    private void StartFinishSequence()
    {
        isDead = true; // Locks input and prevents re-triggering
        StopThrusters();

        if (successSFX)
            audioSource.PlayOneShot(successSFX);
        if (successVFX)
            successVFX.Play();
        gameChannel.RaiseLevelWon();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isDead)
            return;

        if (other.TryGetComponent(out IInteractable interactable))
        {
            interactable.Interact(gameObject);
        }

        if (other.gameObject.CompareTag("Finish"))
        {
            StartFinishSequence();
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead)
            return;

        // 1. Die if any hostile (non-trigger) object is hit
        if (collision.gameObject.CompareTag("Hostile"))
        {
            StartDeathSequence();
            return;
        }

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).thisCollider == topCollider)
            {
                StartDeathSequence();
                return;
            }
        }
    }
}
