using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterMoveBase : MonoBehaviour
{
    [Header("巡逻点设置")]
    public Transform[] waypoints;
    public float moveSpeed = 2f;
    public float waitTimeAtWaypoint = 1f;

    [Header("目标检测")]
    public Transform player;
    public float chaseRange = 5f;
    public float chaseSpeed = 4f;

    [Header("动画")]
    public Animation anim;
    public string walkAnimName = "Walk";
    public string idleAnimName = "Idle";
    public string chaseAnimName = "Run";

    [Header("2D朝向设置")]
    public SpriteRenderer[] spriteRenderer;  // 2D图片渲染器
    public bool flipSpriteHorizontally = true; // 水平翻转

    private int currentWaypointIndex = 0;
    private bool isWaiting = false;
    private bool isChasing = false;

    void Start()
    {
        if (anim != null)
        {
            // 设置默认动画为 Idle
            anim.wrapMode = WrapMode.Loop;  // 设置为循环

            // 播放默认动画
            if (!string.IsNullOrEmpty(idleAnimName))
            {
                anim.Play(idleAnimName);
            }
        }
        if (spriteRenderer.Length == 0)
            spriteRenderer = new SpriteRenderer[] { GetComponent<SpriteRenderer>() };

        if (anim == null)
            anim = GetComponent<Animation>();

        if (player == null && GameObject.FindGameObjectWithTag("Player") != null)
            player = GameObject.FindGameObjectWithTag("Player").transform;

        if (waypoints.Length == 0)
        {
            Debug.LogWarning("没有设置巡逻点！");
            enabled = false;
            return;
        }

        transform.position = waypoints[0].position;
        StartCoroutine(PatrolRoutine());
    }

    void Update()
    {
        CheckPlayerDistance();
    }

    // 核心方法：根据移动方向翻转图片
    private void UpdateFacingDirection(Vector3 direction)
    {
        if (spriteRenderer == null || spriteRenderer.Length == 0) return;

        // 判断移动方向（水平方向）
        if (direction.x > 0.01f) // 向右移动
        {
            if (flipSpriteHorizontally)
            {
                foreach (var sr in spriteRenderer)
                {
                    sr.flipX = false; // 不翻转，面向右
                }
            }
            else
            {
                foreach (var sr in spriteRenderer)
                {
                    sr.flipX = true;
                }
            }
        }
        else if (direction.x < -0.01f) // 向左移动
        {
            if (flipSpriteHorizontally)
            {
                foreach (var sr in spriteRenderer)
                {
                    sr.flipX = true; // 翻转，面向左
                }
            }
            else
            {
                foreach (var sr in spriteRenderer)
                {
                    sr.flipX = false;
                }
            }
        }

        // 注意：不改变 transform.rotation，保持图片始终面向相机
    }

    private IEnumerator PatrolRoutine()
    {
        while (true)
        {
            // 等待追击结束
            while (isChasing)
            {
                yield return null;
            }

            Transform targetWaypoint = waypoints[currentWaypointIndex];

            // ===== 新增：开始移动前先播放行走动画 =====
            if (anim != null && !string.IsNullOrEmpty(walkAnimName))
            {
                anim.Play(walkAnimName);
            }

            // 移动到目标点
            while (Mathf.Abs(transform.position.x - targetWaypoint.position.x) > 0.05f)
            {
                if (isChasing)
                    break;

                float directionX = targetWaypoint.position.x > transform.position.x ? 1 : -1;
                Vector3 direction = new Vector3(directionX, 0, 0);

                float step = moveSpeed * Time.deltaTime;
                float distanceToTarget = Mathf.Abs(transform.position.x - targetWaypoint.position.x);

                if (distanceToTarget <= step)
                {
                    Vector3 newPos = transform.position;
                    newPos.x = targetWaypoint.position.x;
                    transform.position = newPos;
                }
                else
                {
                    transform.position += direction * step;
                }

                UpdateFacingDirection(direction);

                // ===== 确保动画持续播放 =====
                if (anim != null && !string.IsNullOrEmpty(walkAnimName))
                {
                    // 如果动画停止了或不是行走动画，重新播放
                    if (!anim.isPlaying || anim.clip.name != walkAnimName)
                    {
                        anim.Play(walkAnimName);
                    }
                }

                yield return null;
            }

            // 到达目标点后，检查是否还在追击状态
            if (isChasing)
                continue;

            // 确保精确到达（只设置X轴）
            Vector3 finalPos = transform.position;
            finalPos.x = targetWaypoint.position.x;
            transform.position = finalPos;

            // 到达目标点：播放待机动画
            if (anim != null && !string.IsNullOrEmpty(idleAnimName))
            {
                anim.Play(idleAnimName);
            }

            // 等待指定时间
            float waitTimer = 0f;
            while (waitTimer < waitTimeAtWaypoint)
            {
                if (isChasing)
                    break;

                waitTimer += Time.deltaTime;
                yield return null;
            }

            if (isChasing)
                continue;

            // 切换到下一个巡逻点
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }

    private Coroutine chaseCoroutine = null;

    private void CheckPlayerDistance()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= chaseRange && !isChasing)
        {
            // 停止巡逻协程中的等待
            isWaiting = false;

            // 启动追击协程
            if (chaseCoroutine != null)
                StopCoroutine(chaseCoroutine);
            chaseCoroutine = StartCoroutine(ChasePlayer());
        }
        else if (distanceToPlayer > chaseRange && isChasing)
        {
            // 停止追击
            if (chaseCoroutine != null)
            {
                StopCoroutine(chaseCoroutine);
                chaseCoroutine = null;
            }
            isChasing = false;
        }
    }

    private IEnumerator ChasePlayer()
    {
        isChasing = true;
        isWaiting = false;

        while (isChasing && player != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);

            if (distanceToPlayer > chaseRange * 1.5f)
            {
                isChasing = false;
                break;
            }

            // 播放奔跑动画
            if (anim != null && !string.IsNullOrEmpty(chaseAnimName))
            {
                if (!anim.isPlaying || (anim.clip != null && anim.clip.name != chaseAnimName))
                {
                    anim.Play(chaseAnimName);
                }
            }

            // ===== 修复：只追踪X轴方向 =====
            float directionX = player.position.x > transform.position.x ? 1 : -1;
            Vector3 direction = new Vector3(directionX, 0, 0);

            float step = chaseSpeed * Time.deltaTime;
            float distanceToPlayerX = Mathf.Abs(transform.position.x - player.position.x);

            if (distanceToPlayerX <= step)
            {
                Vector3 newPos = transform.position;
                newPos.x = player.position.x;
                transform.position = newPos;
            }
            else
            {
                transform.position += direction * step;
            }

            // 更新朝向
            UpdateFacingDirection(direction);

            yield return null;
        }

        isChasing = false;
        chaseCoroutine = null;
    }

    public void ResetForNewRound()
    {
        StopAllCoroutines();
        chaseCoroutine = null;
        isWaiting = false;
        isChasing = false;
        currentWaypointIndex = 0;

        if (waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
        {
            transform.position = waypoints[0].position;
        }

        if (anim != null && !string.IsNullOrEmpty(idleAnimName))
        {
            anim.Play(idleAnimName);
        }

        if (waypoints != null && waypoints.Length > 0)
        {
            StartCoroutine(PatrolRoutine());
        }
    }

}