using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    public Rigidbody2D rb;
    private Animator animator;
    [SerializeField] private float jumpStrength = 10;
    [SerializeField] private float isGroundCheckLine = 1.1f;
    [SerializeField] private float upwardAcceleration = 4f;
    [SerializeField] private LayerMask groundLayer;
    private bool isGround;
    private bool isJump;
    private PlatformMove standingPlatform; // 脚下站立的移动平台
    public bool IsGround => isGround;
    public bool IsJump => isJump;
    public bool OnPlatform => standingPlatform != null;
    public bool doubleJump = false;//二段跳检测
    // 脚下平台的速度，供 PlayerMove 叠加；没站在平台上时为 Vector2.zero
    public Vector2 PlatformVelocity => standingPlatform != null ? standingPlatform.Velocity : Vector2.zero;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        // print(transform.parent);
    }

    // Update is called once per frame
    void Update()
    {
        // 先检测地面，Jump 和 PlayerAnim 都依赖最新的 isGround
        IsGroundCheck();
        Jump();
        AnimationControl();
        UpdateJumpPhysics();
    }



    private void UpdateJumpPhysics()
    {
        //下落加速:当角色在下落且不在地面时,获得加速度
        //Physics2D是 Unity 里负责 2D 物理查询和全局设置 的静态类
        if (rb.velocity.y < -0.3f && !isGround)
            rb.velocity += new Vector2(0, Physics2D.gravity.y * Time.deltaTime);

        // 长按空格且在上升时，持续增加向上的速度
        if (Input.GetButton("Jump") && isJump && rb.velocity.y > 0)
        {
            // Vector2.up 等于 (0, 1)，所以这里只增加 y 轴速度，不改变 x 轴移动速度
            // upwardAcceleration 是向上的加速度大小；乘以 Time.deltaTime 后表示“每秒增加 upwardAcceleration 个单位速度”，与帧率无关
            // += 表示在当前速度基础上累加，长按期间每帧都会叠加一点向上速度
            // 注意：4f 小于默认重力 9.8f，所以只能轻微补充上升速度，不会无限向上飞
            rb.velocity += Vector2.up * upwardAcceleration * Time.deltaTime;
        }
    }

    /// <summary>
    /// 地面检测
    /// </summary>
    private void IsGroundCheck()
    {
        //地面检测
        //参数一:起始位置
        //参数二:方向
        //参数三:距离
        //参数四:检测指定层
        //返回值:RaycastHit2D
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, isGroundCheckLine, groundLayer);
        bool wasGround = isGround;
        isGround = hit;
        animator.SetBool("isGround", isGround);

        // 刚落地就结束跳跃状态，不能依赖 rb.velocity.y <= 0：
        // 落到上升的平台上时 vy 是正的，会让 isJump 一直为 true，
        // 导致 PlayerMove 的竖直速度锁定失效，第一次到最高点被弹起。
        // 用「离地 -> 着地」的跳变判断，也不会误清掉本帧刚按下的跳跃。
        if (isGround && !wasGround)
        {
            isJump = false;
            doubleJump = false;
        }

        // 顺带记录脚下撞到的平台（如果是移动平台，供 PlayerMove 叠加水平速度）
        // 竖直方向由 PlayerMove.FixedUpdate 在站立时锁定为平台竖直速度
        standingPlatform = hit.collider != null ? hit.collider.GetComponent<PlatformMove>() : null;
    }

    private void AnimationControl()
    {
        //角色跳跃动画
        if (rb.velocity.y > 0.3f)
            animator.SetBool("isJump", true);
        if (rb.velocity.y < 0.3f)
            animator.SetBool("isJump", false);
    }

    private void Jump()
    {
        if (Input.GetButtonDown("Jump") && isGround)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpStrength);
            isJump = true;
        }
        //二段跳：用 else if 避免与地面起跳在同一帧连续触发
        else if (Input.GetButtonDown("Jump") && isJump && !doubleJump)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpStrength);
            doubleJump = true;
        }
    }

    // Unity 的 Gizmos 绘制回调：正确方法名应为 OnDrawGizmos
    private void OnDrawGizmos()
    {
        // 作用：在 Scene 视图中画一条从角色位置垂直向下的辅助线，用来可视化地面检测距离
        // Gizmos 只在编辑器的 Scene 视图中显示，运行打包后的游戏里不会出现
        // 该方法本身没有参数；Gizmos.DrawLine 需要两个点：起点和终点
        // 参数一：transform.position，线段的起点，即角色当前的世界坐标
        // 参数二：new Vector2(角色x, 角色y - isGroundCheck)，线段的终点，表示从角色位置向下延伸 isGroundCheck 个单位
        // isGroundCheck：Inspector 中设置的检测距离，数值越大线越长；Vector2 会自动转换为 Vector3，z 为 0
        Gizmos.DrawLine(transform.position, new Vector2(transform.position.x, transform.position.y - isGroundCheckLine));
    }

    /* ================================================================
     * 以下为"不设父子关系、手动叠加平台位移"的旧方案（已停用，注释保留）
     *
     * 为什么不用它：
     * 实测该方法会导致人物在平台上移动时会被减速。
     * 因此改回第一种方案：
     *   - 平台挂 Kinematic Rigidbody2D，用 rb.velocity 驱动（见 PlatformMove.cs）
     *   - 角色用 SetParent(collision.transform, true) 绑定父子关系
     * 这样平台有真实物理速度，角色自身 rb.velocity 的水平移动不会被抵消。
     *
     * 若想恢复旧方案，注释掉上面的 OnTriggerEnter2D / OnTriggerExit2D，解开下面这段即可
     * （同时把 PlatformMove.cs 改回 PingPong + Lerp 写法）。
     * ================================================================
    private PlatformMove currentPlatform; // 当前站立的移动平台

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == "Brown Off")
            currentPlatform = collision.GetComponent<PlatformMove>();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.name == "Brown Off")
            currentPlatform = null;
    }

    // LateUpdate 在所有 Update 之后执行，此时平台已算好本帧位移
    private void LateUpdate()
    {
        if (currentPlatform != null)
            transform.position += (Vector3)currentPlatform.DeltaMove;
    }
    */
}
