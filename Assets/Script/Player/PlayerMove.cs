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
        // 输入每帧读取，保证响应及时
        moveController = Input.GetAxisRaw("Horizontal");
        // 动画控制
        AnimationControl();
    }

    // 物理速度统一在 FixedUpdate 应用，与 Kinematic 平台的物理步调一致
    void FixedUpdate()
    {
        float platformVx = playerJump != null ? playerJump.PlatformVelocity.x : 0f;
        float vy = rb.velocity.y;

        // 站在移动平台上且没起跳时，竖直速度直接锁定为平台竖直速度
        // 这样平台到最高点由升转降时，角色同步换向，不会残留向上速度而“弹起”
        if (playerJump != null && playerJump.IsGround && playerJump.OnPlatform && !playerJump.IsJump)
        {
            vy = playerJump.PlatformVelocity.y;
            // Debug.Log("代码生效");
        }

        rb.velocity = new Vector2(moveSpeed * moveController + platformVx, vy);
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
}
