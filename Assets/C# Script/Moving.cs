using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Moving : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;
    public float JumpForce;
    private float InputMove;
    private Vector2 moveVector;
    private bool FacingRight = true;
    private bool IsGrounded;
    public Transform feetPos;
    public float checkRadius;
    public LayerMask whatIsGround;
    private float health;
    private int numberOfHearts;
    private Image[] hearts;
    private Sprite fullHeart;
    private Sprite emptyHeart;
    private float heal;
    public VectorValue pos;

    // Start is called before the first frame update
    void Start()
    {
        transform.position = pos.initialVAlue;
        rb = GetComponent<Rigidbody2D>();
    }

    void Flip()
    {
        FacingRight = !FacingRight;
        Vector3 Scaler = transform.localScale;
        Scaler.x *= -1;
        transform.localScale = Scaler;
    }
    private void Update()
    {
        FixUpdate();
        IsGrounded = Physics2D.OverlapCircle(feetPos.position, checkRadius, whatIsGround);
        if (IsGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = Vector2.up * JumpForce;
        }
        
    }
    private void FixUpdate()
    {
        InputMove = Input.GetAxis("Horizontal");
        //moveVector.y = Input.GetAxis("Vertical");
        rb.velocity = new Vector2(InputMove * speed, rb.velocity.y);
        if (FacingRight == false && InputMove > 0)
        {
            Flip();
        }
        else if (FacingRight && InputMove < 0)
        {
            Flip();
        }
    }
}
