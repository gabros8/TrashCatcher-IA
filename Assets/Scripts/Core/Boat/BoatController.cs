using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class BoatController : MonoBehaviour
{
    public GameSettings settings;
    public Transform cargoParent;
    public List<Transform> cargoSlots;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private List<GameObject> carriedTrash = new List<GameObject>();
    private float moveInput;
    private bool isMoving;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        
        // Ensure Rigidbody2D is configured for Zippy Water
        rb.gravityScale = 1f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void Update()
    {
        HandleInput();
    }

    private void FixedUpdate()
    {
        Move();
    }

    public bool IsMoving => isMoving;

    private void HandleInput()
    {
        if (Pointer.current != null && Pointer.current.press.isPressed)
        {
            Vector2 screenPos = Pointer.current.position.ReadValue();
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10f));
            
            if (worldPos.x < transform.position.x)
            {
                moveInput = -1f;
                spriteRenderer.flipX = true;
            }
            else
            {
                moveInput = 1f;
                spriteRenderer.flipX = false;
            }
            isMoving = true;
        }
        else
        {
            moveInput = 0f;
            isMoving = false;
        }
    }

    private void Move()
    {
        if (isMoving)
        {
            rb.linearVelocity = new Vector2(moveInput * settings.boatSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    public bool CanCollectTrash()
    {
        return carriedTrash.Count < settings.maxCargo;
    }

    public void CollectTrash(GameObject trash)
    {
        if (!CanCollectTrash()) return;

        carriedTrash.Add(trash);
        trash.transform.SetParent(cargoSlots[carriedTrash.Count - 1]);
        trash.transform.localPosition = Vector3.zero;
        trash.transform.localRotation = Quaternion.identity;
        
        // Disable physics for collected trash
        Rigidbody2D trashRb = trash.GetComponent<Rigidbody2D>();
        if (trashRb != null) trashRb.simulated = false;
        
        Collider2D trashCollider = trash.GetComponent<Collider2D>();
        if (trashCollider != null) trashCollider.enabled = false;
    }

    public List<GameObject> EmptyCargo()
    {
        List<GameObject> items = new List<GameObject>(carriedTrash);
        carriedTrash.Clear();
        foreach (var item in items)
        {
            item.transform.SetParent(null);
        }
        return items;
    }
}