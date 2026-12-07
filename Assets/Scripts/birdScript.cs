using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D body;
    public Camera camera;

    [SerializeField, Range(1, 30f)]public float flapPower = 30f;
    [SerializeField, Min(0.1f)] private float minFlapCooldown = 0.1f;
    [SerializeField, Min(1f)] private float maxFlapCooldown = 1f;

    [SerializeField, Range(0.01f, 1f)] private float edgeZone = 0.5f;
    [SerializeField, Min(1f)] private float topCooldownMultiplier = 2f;
    [SerializeField, Range(0.1f, 1f)] private float bottomCooldownMultiplier = 0.5f;
    private LogicScript logic;

    private float timer;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

        if (camera == null)
        {
            Debug.LogError("CAMERA MISSING", this);
        }

        ResetTimer();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            logic.PauseGame();
        }

        timer -= Time.deltaTime / GetCooldownMultiplier();
        if (timer <= 0f)
        {
            Flap();
            ResetTimer();
        }
    }

    void ResetTimer()
    {
        timer = Random.Range(minFlapCooldown, maxFlapCooldown);
    }

    float GetCooldownMultiplier()
    {
        if (camera == null)
        {
            return 1f;
        }

        float viewportY = camera.WorldToViewportPoint(transform.position).y;
        float bottomProximity = 1f - Mathf.InverseLerp(0f, edgeZone, viewportY);
        float topProximity = Mathf.InverseLerp(1f - edgeZone, 1f, viewportY);

        float multiplier = Mathf.Lerp(1f, bottomCooldownMultiplier, bottomProximity);
        return Mathf.Lerp(multiplier, topCooldownMultiplier, topProximity);
    }

    void Flap()
    {
        body.linearVelocity = Vector2.up * flapPower;
        logic.PlayFlapSound();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        timer = 0;
        logic.GameOver();
        this.enabled = false;
    }
}
