using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlatformMove : MonoBehaviour
{
    public Transform endPos;
    [SerializeField] private float moveSpeed = 2f;
    private Vector3 startPos;
    private float distance;

    // 平台本帧的速度，供站在上面的角色叠加（ Velocity = 位移 / 时间 ）
    public Vector2 Velocity { get; private set; }

    void Start()
    {
        startPos = transform.position;
        distance = Vector3.Distance(startPos, endPos.position);
    }

    // Update is called once per frame
    void Update()
    {
        /*
         * Mathf.PingPong(float t, float length)
         * 作用：让不断增大的 t 在 0 ~ length 之间来回折返，返回值永远在 [0, length] 内
         * 参数一 t：输入值，一般传持续增长的 Time.time，折返规律为 0→length→0→length...
         * 参数二 length：折返上限，这里传 1，所以返回值在 0~1 之间循环
         * 返回值：0~1 来回变化的进度 t；一个完整往返周期为 2 * length
         *
         * 这里用「速度 × 时间 / 总距离」把速度换算成进度，使平台匀速移动且与帧率无关
         * Mathf.Max 防止起点终点重合时 distance 为 0 导致除零
         */
        float t = Mathf.PingPong(Time.time * moveSpeed / Mathf.Max(distance, 0.0001f), 1f);

        /*
         * Vector3.Lerp(Vector3 a, Vector3 b, float t)
         * 作用：在起点 a 和终点 b 之间按 t 做线性插值，公式 a + (b - a) * t
         * 参数一 a：起点，t=0 时返回该点（这里是平台初始位置 startPos）
         * 参数二 b：终点，t=1 时返回该点（这里是 endPos.position）
         * 参数三 t：插值比例，通常取 0~1；t=0.5 返回中点（这里传 PingPong 的折返进度）
         * 返回值：a 与 b 之间插值后的坐标；t 在 0↔1 来回折返，平台就自动往返
         */
        Vector3 newPos = Vector3.Lerp(startPos, endPos.position, t);
        // 本帧速度 = (新位置 - 旧位置) / 本帧时间，注意要在赋值 transform.position 之前算
        // newPos 与 transform.position 都是 Vector3，转成 Vector2 后相减得到位移
        Velocity = ((Vector2)newPos - (Vector2)transform.position) / Time.deltaTime;
        transform.position = newPos;
    }
}
