using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] private float speed;
    private float input;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        animator = gameObject.GetComponent<Animator>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }


    void FixedUpdate()
    {
        input = Input.GetAxis("Horizontal");

        animator.SetBool("isRunning", rb.linearVelocity.normalized.x != 0);
        spriteRenderer.flipX = rb.linearVelocityX < 0;

        rb.linearVelocity = new Vector2(input * speed, rb.linearVelocityY);
    }
}
