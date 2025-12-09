using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    private Rigidbody2D rb;
    private Vector2 input;
    private Vector2 movement;

    [Header("Health")]
    public int maxHealth = 5;
    public int currentHealth;

    [Header("Audio")]
    private AudioSource audioSource;

    public AudioClip footstepClip;
    public AudioClip hurtClip;
    public AudioClip pickupClip;

    public float footstepInterval = 0.35f;
    private float footstepTimer = 0f;

    public float invincibleTime = 1f;
    private bool isInvincible = false;
    private float invincibleTimer;
    public GameObject losePanel;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;

        audioSource = GetComponent<AudioSource>();

        currentHealth = maxHealth;
    }

    void Update()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");
        movement = input.normalized;

        HandleFootsteps();

        if (isInvincible)
        {
            invincibleTimer -= Time.deltaTime;
            if (invincibleTimer <= 0)
                isInvincible = false;
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    void HandleFootsteps()
{
    bool isMoving = movement.sqrMagnitude > 0.1f;

    if (isMoving)
    {
        if (!audioSource.isPlaying)
        {
            audioSource.clip = footstepClip;
            audioSource.loop = true;
            audioSource.Play();
        }
    }
    else
    {
        if (audioSource.isPlaying && audioSource.clip == footstepClip)
        {
            audioSource.Stop();
        }
    }
}

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip);
    }

    public void ChangeHealth(int amount)
    {
        if (amount < 0)
        {
            if (isInvincible)
                return;

            isInvincible = true;
            invincibleTimer = invincibleTime;

            PlaySound(hurtClip);
        }

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

        Debug.Log("Player Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player Died");

        this.enabled = false;

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.audioSource.Stop();
        }

        if (losePanel != null)
        {
            losePanel.SetActive(true);
        }
    }

    public void PlayPickupSound()
    {
        PlaySound(pickupClip);
    }

    
}
