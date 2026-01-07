using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{
    public float speed = 1.5f;
    public float horizontalLimit = 2.5f;

    [Header("Firing")]
    public float firingSpeed = 3f;
    public float baseFireCooldown = 0.3f;

    public GameObject missilePrefab;
    public GameObject explosionPrefab;

    private Rigidbody2D rb;
    private float cooldownTimer;

    // 🔥 Power-up states
    private bool doubleFire = false;
    private bool rapidFire = false;
    private float currentCooldown;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentCooldown = baseFireCooldown;
    }

    void Update()
    {
        float moveDir = GetMovementInput();
        rb.velocity = new Vector2(moveDir * speed, 0);

        HandleFire(moveDir);
        KeepPlayerInBounds();
    }

    float GetMovementInput()
    {
        float keyboard = Input.GetAxis("Horizontal");
        float touch = 0f;

        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            touch = (t.position.x < Screen.width / 2) ? -1f : 1f;
        }

        return Mathf.Abs(keyboard) > 0.1f ? keyboard : touch;
    }

    void HandleFire(float moveDir)
    {
        cooldownTimer -= Time.deltaTime;

        if (Mathf.Abs(moveDir) > 0.1f && cooldownTimer <= 0)
        {
            FireMissile();
            cooldownTimer = currentCooldown;
        }
    }

    void FireMissile()
    {
        if (doubleFire)
        {
            CreateMissile(new Vector3(-0.2f, 0, 0));
            CreateMissile(new Vector3(0.2f, 0, 0));
        }
        else
        {
            CreateMissile(Vector3.zero);
        }
    }

    void CreateMissile(Vector3 offset)
    {
        GameObject missile = Instantiate(missilePrefab);
        missile.transform.position = transform.position + offset;
        missile.GetComponent<Rigidbody2D>().velocity = Vector2.up * firingSpeed;
        Destroy(missile, 2f);
    }

    void KeepPlayerInBounds()
    {
        float x = Mathf.Clamp(transform.position.x, -horizontalLimit, horizontalLimit);
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }

    // 💥 Collision
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyMissile") || other.CompareTag("Enemy"))
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }

    // 🔌 POWER-UP API
    public void ActivateDoubleFire(float duration)
    {
        StartCoroutine(DoubleFireRoutine(duration));
    }

    public void ActivateRapidFire(float duration, float newCooldown)
    {
        StartCoroutine(RapidFireRoutine(duration, newCooldown));
    }

    IEnumerator DoubleFireRoutine(float duration)
    {
        doubleFire = true;
        yield return new WaitForSeconds(duration);
        doubleFire = false;
    }

    IEnumerator RapidFireRoutine(float duration, float cooldown)
    {
        rapidFire = true;
        currentCooldown = cooldown;
        yield return new WaitForSeconds(duration);
        currentCooldown = baseFireCooldown;
        rapidFire = false;
    }
}
