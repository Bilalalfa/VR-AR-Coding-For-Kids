using UnityEngine;

public class RotateGlobe : MonoBehaviour
{
    public float speed = 10f;

    void Update()
    {
        transform.Rotate(0, speed * Time.deltaTime, 0);
    }
}