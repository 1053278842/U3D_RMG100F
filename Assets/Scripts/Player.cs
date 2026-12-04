using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    Animator anim;
    Rigidbody2D rb;

    public float speed;
    public GameObject groundCheck;
    public float checkRadius;
    public LayerMask platform;
    float xVelocity;//存放左右方向
    bool isOnGround;

    bool playerDead;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        isOnGround = Physics2D.OverlapCircle(groundCheck.transform.position, checkRadius,platform);
        anim.SetBool("isOnGround", isOnGround);
        MoveMent();
    }
    void MoveMent()
    {
        xVelocity = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(xVelocity * speed , rb.velocity.y);
        anim.SetFloat("speed", Mathf.Abs(rb.velocity.x));//改变动画（idle-run)
        if (xVelocity!=0)
        {
            transform.localScale = new Vector3(xVelocity, 1, 1);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.transform.position, checkRadius);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Fan"))
        {
            rb.velocity = new Vector2(rb.velocity.x, 11f);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Spike"))
        {
            anim.SetTrigger("dead");
        }
    }
    public void PlayerDead()
    {
        playerDead = true;
        GameManager.instance.GameOver(playerDead);
    }
}
