using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;
    private PlayerJump playerJump;
    [SerializeField] private float moveSpeed = 2;
    public float moveController;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        playerJump = GetComponent<PlayerJump>();
    }

    // Update is called once per frame
    void Update()
    {
        //左右移动
        XMove();

        //动画控制
        AnimationControl();

    }

    private void AnimationControl()
    {
        animator.SetBool("isRun", moveController != 0);

        //角色翻转
        if (rb.velocity.x > 0)
        {
            //既可以使用Vector2也可以使用Vector3,Vector2只改变xy轴
            transform.localScale = new Vector2(1, 1);
        }
        else if (rb.velocity.x < 0)
        {
            transform.localScale = new Vector2(-1, 1);
        }
    }

    private void XMove()
    {
        moveController = Input.GetAxisRaw("Horizontal");
        // 站在移动平台上时叠加平台速度，既跟着平台走又不影响自身左右移动
        float platformVx = playerJump != null ? playerJump.PlatformVelocity.x : 0f;
        rb.velocity = new Vector2(moveSpeed * moveController + platformVx, rb.velocity.y);
    }
}
