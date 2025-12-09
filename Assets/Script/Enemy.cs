using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public Transform[] waypoints;
    public bool loop = true;
    public int damage = -1;

    private int currentIndex = 0;
    private Rigidbody2D rb;
    private bool forward = true;

    [Header("Warning Light")]
    public SpriteRenderer warningLight;
    public float pulseSpeed = 3f;
    public float minAlpha = 0.1f;
    public float maxAlpha = 0.5f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip robotMoveClip;
    public float hearDistance = 6f;

    private Transform player;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        player = GameObject.FindWithTag("Player")?.transform;

        if (audioSource != null)
        {
            audioSource.loop = true;
            audioSource.clip = robotMoveClip;
        }

        if (waypoints.Length == 0)
            Debug.LogWarning("EnemyPatrol: No waypoints assigned!");
    }

    void FixedUpdate()
    {
        if (waypoints.Length == 0) return;

        PatrolMovement();
        HandleWarningLight();
        HandleRobotSound();
    }

    void PatrolMovement()
    {
        Transform target = waypoints[currentIndex];
        Vector2 direction = (target.position - transform.position).normalized;

        rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
            AdvanceWaypoint();
    }

    void AdvanceWaypoint()
    {
        if (loop)
        {
            currentIndex = (currentIndex + 1) % waypoints.Length;
        }
        else
        {
            if (forward)
            {
                currentIndex++;
                if (currentIndex >= waypoints.Length - 1)
                    forward = false;
            }
            else
            {
                currentIndex--;
                if (currentIndex <= 0)
                    forward = true;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();

        if (player != null)
            player.ChangeHealth(damage);
    }

    void HandleWarningLight()
    {
        if (warningLight == null) return;

        float alpha = Mathf.Lerp(minAlpha, maxAlpha,
            (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);

        Color c = warningLight.color;
        c.a = alpha;
        warningLight.color = c;
    }

    void HandleRobotSound()
    {
        if (audioSource == null || player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);
        bool playerNear = distance <= hearDistance;

        bool isMoving = Vector2.Distance(transform.position, waypoints[currentIndex].position) > 0.1f;

        if (playerNear && isMoving)
        {
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
        }
    }
}
