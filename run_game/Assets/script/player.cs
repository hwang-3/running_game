using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{
    // Start is called before the first frame update
    public float jump_P = 5f;
    private Rigidbody2D rb;
    int jumping = 0;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
    }
    void Jump()
    {
        if(jumping < 3)//점프횟수 2회까지
        {
            jumping++;
            rb.AddForce(Vector2.up * jump_P, ForceMode2D.Impulse);    
        }
        void OnCollisionEnter2D(Collision2D collision2D)
        {
            if(collision2D.tag = "ground") //점프 횟수 초기화
            {
                jumping = 0;
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            Jump();
        }
        
        



    }
}
