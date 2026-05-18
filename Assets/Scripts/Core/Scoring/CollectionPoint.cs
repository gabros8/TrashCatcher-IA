using UnityEngine;
using System.Collections.Generic;

public class CollectionPoint : MonoBehaviour
{
    public ScoreManager scoreManager;
    public GameEvent onTrashDeposited;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            BoatController boat = collision.GetComponent<BoatController>();
            if (boat != null)
            {
                List<GameObject> items = boat.EmptyCargo();
                if (items.Count > 0)
                {
                    foreach (var item in items)
                    {
                        scoreManager.AddScore(100);
                        item.SetActive(false); // Return to pool
                    }
                    onTrashDeposited?.Raise();
                }
            }
        }
    }
}