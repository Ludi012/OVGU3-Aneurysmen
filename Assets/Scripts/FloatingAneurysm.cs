using UnityEngine;

public class FloatingAneurysm : MonoBehaviour
{
    public float floatHeight = 0.15f;
    public float floatSpeed = 1f;
    public float rotationSpeed = 10f;

    private Vector3 startPosition; 

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.position = startPosition + Vector3.up * Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
