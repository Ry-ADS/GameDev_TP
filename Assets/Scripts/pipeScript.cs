using UnityEngine;

public class PipeScript : MonoBehaviour
{
    private static float sharedSpeedIncrease;

    public float initialMoveSpeed = 5;
    [SerializeField, Range(0.1f, 1f)] public float speedMultiplier = 0.2f;
    public float maxMoveSpeed = 50;
    public float killZone = -50;

    public float CurrentMoveSpeed
    {
        get { return Mathf.Min(initialMoveSpeed + sharedSpeedIncrease, maxMoveSpeed); }
    }

    void Update()
    {
        transform.position += Vector3.left * CurrentMoveSpeed * Time.deltaTime;

        if (transform.position.x <= killZone)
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
