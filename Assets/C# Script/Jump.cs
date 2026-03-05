using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jump : MonoBehaviour
{
    Rigidbody2D rb;
    public bool ReadyJump;
    public bool ReadyGround;
    public int forceJump;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void JumpPlayer()
    {
        ReadyJump = true;
    }
    private void FixedUpdate()
    {
        if (ReadyJump && ReadyGround)
        {
            rb.AddForce(new Vector2(0, forceJump));
            ReadyJump = false;
            ReadyGround = false;
        }       
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            ReadyGround = true;
        }
        else
        {
            ReadyGround= false;
        }
    }
}
