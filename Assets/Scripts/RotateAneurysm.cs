using UnityEngine;

public class RotateAneurysm : MonoBehaviour
{
    public float rotationSpeed = 4f;

    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
