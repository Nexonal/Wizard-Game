using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

public class Player_MovementControl : MonoBehaviour
{
    [SerializeField] float Movement_Speed = 10.0f;
    [SerializeField] private Transform Casting_staff;

    private Rigidbody2D rb;
    private Vector2 inputDir;

    public bool canMove = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
       
    }

    void RotateToMouse()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        Vector2 direction = (Vector2)(mouseWorldPos - transform.position);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        Casting_staff.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    // Update is called once per frame
    void Update()
    {
        RotateToMouse();
        // Get WASD / Arrow key input
        inputDir = Vector2.zero;

        if (Keyboard.current.wKey.isPressed)
            inputDir.y = 1;

        if (Keyboard.current.sKey.isPressed)
            inputDir.y = -1;

        if (Keyboard.current.aKey.isPressed)
            inputDir.x = -1;

        if (Keyboard.current.dKey.isPressed)
            inputDir.x = 1;

        inputDir = inputDir.normalized;

 
    }

    void FixedUpdate()
    {
        if (!canMove)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = inputDir * Movement_Speed;
    }

}
