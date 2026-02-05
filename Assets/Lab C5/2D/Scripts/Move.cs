using UnityEngine;

public class PlayerMove2D : MonoBehaviour
{
    public float speed = 6f;
    Rigidbody2D rb;
    float moveX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveX = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(moveX * speed, rb.velocity.y);
    }
}
