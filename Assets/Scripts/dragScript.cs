using UnityEngine;
using UnityEngine.InputSystem;

public class DragObject2D : MonoBehaviour
{
    public GameObject topPipe;
    public GameObject bottomPipe;
    public AudioClip dragSoundClip;
    private BoxCollider2D boxCollider;
    private Camera camera;
    private AudioSource dragAudioSource;
    private SpriteRenderer topPipeSpriteRenderer;
    private SpriteRenderer bottomPipeSpriteRenderer;
    private Vector3 offset;
    private bool isDragging;

    void Start()
    {
        camera = Camera.main;
        dragAudioSource = GetComponent<AudioSource>();
        if (dragAudioSource == null)
        {
            dragAudioSource = gameObject.AddComponent<AudioSource>();
        }

        dragAudioSource.playOnAwake = false;
        dragAudioSource.loop = true;
        dragAudioSource.spatialBlend = 0f;
        dragAudioSource.clip = dragSoundClip;

        if (dragSoundClip == null)
        {
            Debug.LogError("DRAG SOUND CLIP MISSING", this);
        }

        boxCollider = GetComponent<BoxCollider2D>();

        if (boxCollider == null)
        {
            Debug.LogError("BOX COLLIDER 2D MISSING", this);
        }

        if (topPipe == null)
        {
            Debug.LogError("TOP PIPE MISSING", this);
        }
        else
        {
            topPipeSpriteRenderer = topPipe.GetComponent<SpriteRenderer>();
            if (topPipeSpriteRenderer == null)
            {
                Debug.LogError("TOP PIPE SPRITE RENDERER MISSING", this);
            }
        }

        if (bottomPipe == null)
        {
            Debug.LogError("BOTTOM PIPE MISSING", this);
        }
        else
        {
            bottomPipeSpriteRenderer = bottomPipe.GetComponent<SpriteRenderer>();
            if (bottomPipeSpriteRenderer == null)
            {
                Debug.LogError("BOTTOM PIPE SPRITE RENDERER MISSING", this);
            }
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            isDragging = false;
            StopDragSound();
            return;
        }

        Pointer pointer = Pointer.current;
        if (camera == null || boxCollider == null || topPipeSpriteRenderer == null ||
            bottomPipeSpriteRenderer == null || pointer == null)
        {
            isDragging = false;
            StopDragSound();
            return;
        }

        Vector3 pointerWorldPos = GetPointerWorldPos(pointer);

        if (pointer.press.wasPressedThisFrame && boxCollider.OverlapPoint(pointerWorldPos))
        {
            offset = transform.position - pointerWorldPos;
            isDragging = true;
            PlayDragSound();
        }

        if (pointer.press.wasReleasedThisFrame)
        {
            isDragging = false;
            StopDragSound();
        }

        if (isDragging)
        {
            Vector3 position = pointerWorldPos + offset;
            float cameraDepth = camera.WorldToScreenPoint(transform.position).z;
            float viewportBottom = camera.ViewportToWorldPoint(new Vector3(0.5f, 0f, cameraDepth)).y;
            float viewportTop = camera.ViewportToWorldPoint(new Vector3(0.5f, 1f, cameraDepth)).y;
            float topPipeTipOffset = topPipeSpriteRenderer.bounds.max.y - transform.position.y;
            float bottomPipeTipOffset = bottomPipeSpriteRenderer.bounds.min.y - transform.position.y;
            float minY = viewportTop - topPipeTipOffset;
            float maxY = viewportBottom - bottomPipeTipOffset;

            if (minY > maxY)
            {
                Debug.LogError("PIPE SPRITE TIPS DO NOT ALLOW A VALID VIEWPORT DRAG RANGE.", this);
                isDragging = false;
                StopDragSound();
                return;
            }

            position.y = Mathf.Clamp(position.y, minY, maxY);
            transform.position = new Vector3(transform.position.x, position.y, transform.position.z);
        }
    }

    void OnDisable()
    {
        isDragging = false;
        StopDragSound();
    }

    private void PlayDragSound()
    {
        if (dragAudioSource != null && dragSoundClip != null && !dragAudioSource.isPlaying)
        {
            dragAudioSource.Play();
        }
    }

    private void StopDragSound()
    {
        if (dragAudioSource != null && dragAudioSource.isPlaying)
        {
            dragAudioSource.Stop();
        }
    }

    private Vector3 GetPointerWorldPos(Pointer pointer)
    {
        Vector3 pointerPosition = pointer.position.ReadValue();

        pointerPosition.z = camera.WorldToScreenPoint(transform.position).z;

        return camera.ScreenToWorldPoint(pointerPosition);
    }
}
