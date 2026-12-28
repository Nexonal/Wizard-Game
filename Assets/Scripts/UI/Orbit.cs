using UnityEngine;

public class Orbit : MonoBehaviour
{

    public Transform centerObject;
    public float radius = 3f;
    public float speed = 30f;
    public float angleOffset;

    private float angle;

    void Start()
    {
        angle = angleOffset;
    }

    void Update()
    {
        if (centerObject == null) return;

        angle += speed * Time.deltaTime;

        float x = Mathf.Cos(angle * Mathf.Deg2Rad) * radius;
        float y = Mathf.Sin(angle * Mathf.Deg2Rad) * radius;

        transform.position = centerObject.position + new Vector3(x, y, 0f);
    }

}
