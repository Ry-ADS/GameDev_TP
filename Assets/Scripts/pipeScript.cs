using UnityEngine;

public class PipeScript : MonoBehaviour
{
    private static float sharedSpeedIncrease;

    public float initialMoveSpeed = 5;
    [SerializeField, Range(0.01f, 1f)] public float speedMultiplier = 0.2f;
    public float maxMoveSpeed = 50;
    public float killZone = -50;
    [SerializeField, Min(0f)] private float despawnMargin = 5f;
    private Camera gameCamera;

    public float CurrentMoveSpeed
    {
        get { return Mathf.Min(initialMoveSpeed + sharedSpeedIncrease, maxMoveSpeed); }
    }

    void Awake()
    {
        gameCamera = Camera.main;
    }

    void Update()
    {
        transform.position += Vector3.left * CurrentMoveSpeed * Time.deltaTime;

        float currentKillZone = killZone;
        if (gameCamera != null)
        {
            float cameraDepth = Mathf.Abs(transform.position.z - gameCamera.transform.position.z);
            currentKillZone = gameCamera.ViewportToWorldPoint(new Vector3(0f, 0.5f, cameraDepth)).x - despawnMargin;
        }

        if (transform.position.x <= currentKillZone)
        {
            Destroy(gameObject);
        }
    }

    public void addSpeed(float score)
    {
        float maxSpeedIncrease = Mathf.Max(0f, maxMoveSpeed - initialMoveSpeed);
        sharedSpeedIncrease = Mathf.Min(
            sharedSpeedIncrease + (score * speedMultiplier),
            maxSpeedIncrease);
    }

    public static void ResetSpeed()
    {
        sharedSpeedIncrease = 0f;
    }
}
