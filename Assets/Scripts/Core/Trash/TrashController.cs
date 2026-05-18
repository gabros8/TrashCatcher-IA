using UnityEngine;
using System.Collections;

public class TrashController : MonoBehaviour
{
    public enum TrashState { Falling, Floating, Sinking, Collected }
    public TrashState CurrentState { get; private set; } = TrashState.Falling;

    public TrashData trashData;
    public GameEvent onTrashSunk;
    public GameEvent onTrashCollected;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private float floatTimer = 5f;
    private bool isInWater = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void Initialize(TrashData data)
    {
        trashData = data;
        spriteRenderer.sprite = data.sprite;
        CurrentState = TrashState.Falling;
        rb.simulated = true;
        rb.gravityScale = 1f;
        GetComponent<Collider2D>().enabled = true;
        isInWater = false;
        floatTimer = 5f;
        transform.localScale = Vector3.one;
        spriteRenderer.color = Color.white;
    }

    private void Update()
    {
        if (CurrentState == TrashState.Floating)
        {
            floatTimer -= Time.deltaTime;
            if (floatTimer <= 0)
            {
                Sink();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Water") && CurrentState == TrashState.Falling)
        {
            CurrentState = TrashState.Floating;
            isInWater = true;
        }
        
        if (collision.CompareTag("Player") && CurrentState != TrashState.Collected)
        {
            BoatController boat = collision.GetComponent<BoatController>();
            if (boat != null && boat.CanCollectTrash())
            {
                Collect(boat);
            }
        }
    }

    private void Sink()
    {
        CurrentState = TrashState.Sinking;
        rb.gravityScale = 0.5f; // Sink slowly
        StartCoroutine(SinkRoutine());
    }

    private IEnumerator SinkRoutine()
    {
        float duration = 2f;
        float elapsed = 0f;
        Color startColor = spriteRenderer.color;
        Vector3 startScale = transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            spriteRenderer.color = Color.Lerp(startColor, new Color(startColor.r, startColor.g, startColor.b, 0), t);
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }

        onTrashSunk?.Raise();
        gameObject.SetActive(false); // Return to pool
    }

    private void Collect(BoatController boat)
    {
        CurrentState = TrashState.Collected;
        boat.CollectTrash(gameObject);
        onTrashCollected?.Raise();
    }
}