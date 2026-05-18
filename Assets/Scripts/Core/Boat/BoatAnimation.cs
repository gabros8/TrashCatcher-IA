using UnityEngine;

public class BoatAnimation : MonoBehaviour
{
    [SerializeField] private float tiltAngle = 5f;
    [SerializeField] private float tiltSpeed = 2f;
    
    private float timer;

    private void Update()
    {
        timer += Time.deltaTime * tiltSpeed;
        float angle = Mathf.Sin(timer) * tiltAngle;
        transform.localRotation = Quaternion.Euler(0, 0, angle);
    }
}