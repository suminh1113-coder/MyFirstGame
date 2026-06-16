using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMove : MonoBehaviour
{
    private Vector2 inputVec;

    public float defaultSpeed = 10f;
    public float speed = 10f;
    public float jumpPower = 5f;
    private bool isJump = false;
    private bool isDash;
    public float DashSpeed;
    public float DefaultTime;
    public float DashTime;


    private Rigidbody2D rigid;

    private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame

    private void Jump()
    {
        if (isJump) return;
    
        isJump = true;
        rigid.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.name.Equals("Ground"))
        {
            isJump = false;
        }
    }

    private bool jumpRequested = false;
    void Update()
    {
        //점프 만들기
        if (Input.GetButtonDown("Jump"))
        {
            jumpRequested = true;
        }
        //이건 이동임
        inputVec.x = Input.GetAxis("Horizontal");

        if(inputVec.x > 0)
        {
            Vector2 newScale = new Vector2(-Mathf.Abs(transform.localScale.x), transform.localScale.y);
            transform.localScale = newScale;
        }else if (inputVec.x < 0)
        {
            Vector2 newScale = new Vector2(Mathf.Abs(transform.localScale.x), transform.localScale.y);
            transform.localScale = newScale;
        }

        if (inputVec.x != 0)
        {
            anim.SetBool("isMoving", true);
        }
        else
        {
            anim.SetBool("isMoving", false);
        }


        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            if(DashTime <= 0) isDash = true;
        }

         if(DashTime > 0.01f)
        {
            anim.SetBool("isDash", true);
        }
        else
        {
            anim.SetBool("isDash", false);
        }
    }

    void FixedUpdate()
    {
        if (jumpRequested)
        {
            Jump();
            jumpRequested = false;
        }

        //대시 만들기

        if(DashTime <= 0)
        {
            speed = defaultSpeed;
            rigid.gravityScale = 2;
            if (isDash)
            {
                DashTime = DefaultTime;
                isDash = false;
                rigid.linearVelocityY = 0;
            }
        }
        else
        {
            DashTime -= Time.fixedDeltaTime;
            speed = DashSpeed;
            rigid.gravityScale = 0;
            if(rigid.linearVelocityY < jumpPower)
            {
                rigid.linearVelocityY = 0;
            }
            
        }


            // rigid.velocity = new Vector2(inputVec.x * speed, rigid.velocity.y);
            rigid.linearVelocityX = inputVec.x * speed;
        // rigid.linearVelocityY = rigid.linearVelocity.y;
    }
}
