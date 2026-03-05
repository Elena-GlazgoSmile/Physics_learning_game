using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zeny : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 100.5f;
    private Vector2 moveVector;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        moveVector.x = Input.GetAxis("Horizontal");
        //moveVector.y = Input.GetAxis("Vertical");
        rb.MovePosition(rb.position + moveVector * speed * Time.deltaTime);
    }
}
