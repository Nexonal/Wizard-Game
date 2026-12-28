using UnityEngine;

public class ScreenWrap : MonoBehaviour
{
    [SerializeField] private float horizontalLimit = 10f;
    [SerializeField] private float verticalLimit = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = transform.position;

        // Horizontal wrap
        if (pos.x > horizontalLimit)
        {
            pos.x = -horizontalLimit;
        }
        else if (pos.x < -horizontalLimit)
        {
            pos.x = horizontalLimit;
        }

        // Vertical wrap
        if (pos.y > verticalLimit)
        {
            pos.y = -verticalLimit;
        }
        else if (pos.y < -verticalLimit)
        {
            pos.y = verticalLimit;
        }

        transform.position = pos;
    }
}
