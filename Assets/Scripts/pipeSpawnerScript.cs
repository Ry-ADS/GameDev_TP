using UnityEngine;

public class pipeSpawnerScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 4;
    public float heightOffset = 10;
    private float timer;
    private PipeScript pipeSpeedSettings;
    private float baseMoveSpeed;

    void Start()
    {
        PipeScript.ResetSpeed();

        if (pipe == null)
        {
            Debug.LogError("PIPE PREFAB MISSING", this);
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

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowest, highest), 0), transform.rotation);
    }
}
