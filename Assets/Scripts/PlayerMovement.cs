using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] private float speed;
    private float input;

    [SerializeField] private Rigidbody2D rb;


    void FixedUpdate()
    {
        input = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(input * speed, rb.linearVelocityY);
    }
}
