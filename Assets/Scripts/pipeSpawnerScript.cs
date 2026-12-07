using UnityEngine;

public class pipeSpawnerScript : MonoBehaviour
{
    private const float SpawnMargin = 0.75f;

    public GameObject pipe;
    public float spawnRate = 4;
    public float heightOffset = 10;
    private float timer;
    private PipeScript pipeSpeedSettings;
    private float baseMoveSpeed;
    private Camera gameCamera;

    void Start()
    {
        PipeScript.ResetSpeed();
        gameCamera = Camera.main;

        if (pipe == null)
        {
            Debug.LogError("PIPE PREFAB MISSING", this);
            enabled = false;
            return;
        }

        if (gameCamera == null)
        {
            Debug.LogError("MAIN CAMERA MISSING", this);
            enabled = false;
            return;
        }

        pipeSpeedSettings = pipe.GetComponent<PipeScript>();
        if (pipeSpeedSettings == null)
        {
            Debug.LogError("PIPE SCRIPT MISSING FROM PIPE PREFAB", this);
            enabled = false;
            return;
        }

        baseMoveSpeed = pipeSpeedSettings.CurrentMoveSpeed;
        if (baseMoveSpeed <= 0f)
        {
            Debug.LogError("PIPE BASE MOVE SPEED MUST BE GREATER THAN ZERO", this);
            enabled = false;
            return;
        }

        SpawnPipe();
    }

    void Update()
    {
        float currentSpawnRate = spawnRate * baseMoveSpeed / pipeSpeedSettings.CurrentMoveSpeed;

        if (timer < currentSpawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            SpawnPipe();
            timer = 0;
        }
    }

    void SpawnPipe()
    {
        float lowest = transform.position.y - heightOffset;
        float highest = transform.position.y + heightOffset;
        float cameraDepth = Mathf.Abs(transform.position.z - gameCamera.transform.position.z);
        float rightEdge = gameCamera.ViewportToWorldPoint(new Vector3(1f, 0.5f, cameraDepth)).x;

        Instantiate(
            pipe,
            new Vector3(rightEdge + SpawnMargin, Random.Range(lowest, highest), transform.position.z),
            transform.rotation);
    }
}
