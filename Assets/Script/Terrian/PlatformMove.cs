using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// 要求平台物体上有 Rigidbody2D，脚本会自动设为 Kinematic
[RequireComponent(typeof(Rigidbody2D))]
public class PlatformMove : MonoBehaviour
{
    public Transform endPos;
    [SerializeField] private float moveSpeed = 2f;

    private Rigidbody2D rb;
    private Vector2 startPos;
    private Vector2 targetPos;
    private bool toEnd = true;

    // 平台本帧速度，供站在上面的角色叠加水平速度
    public Vector2 Velocity { get; private set; }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Kinematic：由代码用物理速度驱动，不受重力影响，但能稳定托起/带动 Dynamic 角色
        rb.bodyType = RigidbodyType2D.Kinematic;
        startPos = transform.position;
        targetPos = endPos.position;
    }

    void FixedUpdate()
    {
        // 去程走向 targetPos，回程返回 startPos
        Vector2 destination = toEnd ? targetPos : startPos;

        // 到达端点附近就切换方向，避免在端点来回抖动
        if (Vector2.Distance(rb.position, destination) < 0.05f)
            toEnd = !toEnd;

        // 计算本帧速度，再用 MovePosition 驱动物理体
        // Unity 会通过碰撞把站在上面的角色一起带动，竖直方向不需要角色手动跟随
        Velocity = (destination - rb.position).normalized * moveSpeed;
        rb.MovePosition(rb.position + Velocity * Time.fixedDeltaTime);
    }

    /* ================================================================
     * 以下为之前学习的 PingPong + Lerp 写法（已停用，注释保留）
     *
     * 为什么要改：
     * 1. 原写法每帧直接改 transform.position，属于"瞬移"，没有真实物理速度；
     * 2. 平台上下移动时角色靠重力追不上瞬移的平台，地面射线时有时无，
     *    导致 isGround 反复跳变，动画在 idle / fall 之间不断闪烁；
     * 3. 改为 Kinematic Rigidbody2D + MovePosition 后，平台是真实物理运动，
     *    竖直方向由物理引擎稳定托起角色，水平方向由角色叠加平台速度。
     *
     * 若想恢复旧写法，注释掉上面的 Start / FixedUpdate，解开下面这段即可
     * （同时把 PlayerJump.cs 的竖直跟随和 PlayerMove.cs 的速度叠加去掉）。
     * ================================================================
    private Vector3 startPos;
    private float distance;

    void Start()
    {
        startPos = transform.position;
        distance = Vector3.Distance(startPos, endPos.position);
    }

    void Update()
    {
        float t = Mathf.PingPong(Time.time * moveSpeed / Mathf.Max(distance, 0.0001f), 1f);
        Vector3 newPos = Vector3.Lerp(startPos, endPos.position, t);
        Velocity = ((Vector2)newPos - (Vector2)transform.position) / Time.deltaTime;
        transform.position = newPos;
    }
    */
}
