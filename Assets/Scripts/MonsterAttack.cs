using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MonsterAttack : MonoBehaviour
{
    [Header("攻击设置")]
    public Transform AttackPoint;
    public float AttackAreaRadius = 1.5f;
    public LayerMask playerLayer;
    public int damageAmount = 1; // 每次攻击造成的伤害值

    [Header("血条设置")]
    public string heartFolderPath = "heartbar"; // 心形文件夹路径
    public GameObject[] hearts; // 存储三颗心

    private Animation anim;
    private bool hasAttacked;
    public float attackCooldown = 0.8f;
    private bool isDead = false;
    private float lastAttackTime = -999f;
    private BoxCollider2D boxCollider;
    public SpriteRenderer bodyspriteRenderer;

    // 静态字段，所有怪物实例共享
    private static List<MonsterAttack> allMonsters = new List<MonsterAttack>();
    private static bool isGameWinning = false; // 防止重复触发胜利
    private static bool isCheckingWin = false;
    private static bool canCheckWin = false; // 仅在正式开局后才检测胜利，避免场景切换时误触发
    private static bool hadMonstersThisRound = false; // 本局是否曾注册过怪物
    private bool pendingWinCheck = false; // 标记是否为战斗击杀（而非场景卸载）

    /// <summary>
    /// 玩家点击开始或直接进入 game 场景时调用，重置状态并允许胜利检测。
    /// </summary>
    public static void BeginGameplay()
    {
        isGameWinning = false;
        isCheckingWin = false;
        canCheckWin = true;
        allMonsters.RemoveAll(monster => monster == null);
        hadMonstersThisRound = allMonsters.Count > 0;
    }

    /// <summary>
    /// 场景切换前调用，防止卸载怪物时误判为全灭。
    /// </summary>
    public static void PauseWinCheck()
    {
        canCheckWin = false;
    }

    public static void ResetStaticState()
    {
        isGameWinning = false;
        isCheckingWin = false;
        canCheckWin = false;
        hadMonstersThisRound = false;
        allMonsters.Clear();
    }

    public void ResetForNewRound()
    {
        pendingWinCheck = false;
        isDead = false;
        hasAttacked = false;
        lastAttackTime = -999f;

        gameObject.SetActive(true);

        if (boxCollider == null)
        {
            boxCollider = GetComponent<BoxCollider2D>();
        }
        if (boxCollider != null)
        {
            boxCollider.enabled = true;
        }

        FindHeartBar();
        if (hearts != null)
        {
            foreach (GameObject heart in hearts)
            {
                if (heart != null) heart.SetActive(true);
            }
        }

        if (anim != null && !string.IsNullOrEmpty(idleAnimNameFallback()))
        {
            anim.Play(idleAnimNameFallback());
        }

        if (!allMonsters.Contains(this))
        {
            allMonsters.Add(this);
        }
    }

    private string idleAnimNameFallback()
    {
        MonsterMoveBase mover = GetComponent<MonsterMoveBase>();
        return mover != null ? mover.idleAnimName : "Idle";
    }

    /// <summary>
    /// 玩家攻击击杀怪物时调用。
    /// </summary>
    public void Eliminate()
    {
        pendingWinCheck = true;
        gameObject.SetActive(false);
    }

    void Start()
    {
        anim = GetComponent<Animation>();

        // 将自己注册到静态列表中
        if (!allMonsters.Contains(this))
        {
            allMonsters.Add(this);
        }

        if (gameObject.scene.name == "game")
        {
            hadMonstersThisRound = true;
        }

        // 直接从 game 场景启动 Play 时自动开启胜利检测
        if (!canCheckWin && gameObject.scene.name == "game" && SceneManager.sceneCount == 1)
        {
            BeginGameplay();
        }

        // 自动查找攻击点
        if (AttackPoint == null)
        {
            AttackPoint = transform.Find("AttackPoint");
            if (AttackPoint == null)
            {
                Debug.LogError("找不到 AttackPoint！请在 Inspector 中手动赋值");
            }
        }

        // 自动查找心形血条
        FindHeartBar();

        boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider == null)
        {
            boxCollider = gameObject.AddComponent<BoxCollider2D>();
        }
        boxCollider.isTrigger = true; // 设为触发器，不会产生物理碰撞
    }

    void OnEnable()
    {
        // 重新启用时重新注册（如果之前被禁用又启用）
        if (!allMonsters.Contains(this) && !isDead)
        {
            allMonsters.Add(this);
        }
    }

    void OnDisable()
    {
        if (allMonsters.Contains(this))
        {
            allMonsters.Remove(this);
        }

        // 仅战斗击杀才检测胜利；场景卸载时也会 OnDisable，但 pendingWinCheck 为 false
        if (pendingWinCheck)
        {
            pendingWinCheck = false;
            TryTriggerWin();
        }
    }

    void OnDestroy()
    {
        // 从静态列表中移除自己（防止残留）
        if (allMonsters.Contains(this))
        {
            allMonsters.Remove(this);
        }
    }

    void Update()
    {
        if (isDead) return;
    }

    private void UpdateAttackAreaPosition()
    {
        if (AttackPoint != null)
        {
            // 根据怪物的朝向调整攻击点位置
            float Dx = AttackPoint.localPosition.x;
            float Dy = AttackPoint.localPosition.y;
            float Dz = AttackPoint.localPosition.z;
            if (bodyspriteRenderer != null && bodyspriteRenderer.flipX)
            {
                AttackPoint.localPosition = new Vector3(-Dx, Dy, Dz); // 向左
            }
            else
            {
                AttackPoint.localPosition = new Vector3(Dx, Dy, Dz); // 向右
            }
        }
    }

    // 查找并初始化心形血条
    void FindHeartBar()
    {
        // 查找心形文件夹
        GameObject heartFolder = GameObject.Find(heartFolderPath);
        if (heartFolder == null)
        {
            Debug.LogError($"找不到 {heartFolderPath} 文件夹！");
            return;
        }

        // 获取所有心形（按名字排序）
        hearts = new GameObject[3];
        for (int i = 0; i < 3; i++)
        {
            string heartName = i == 0 ? "heart" : $"heart ({i})";
            hearts[i] = heartFolder.transform.Find(heartName)?.gameObject;

            if (hearts[i] == null)
            {
                Debug.LogError($"找不到心形: {heartName}");
            }
        }
    }

    // 怪物攻击方法（由外部调用，比如动画事件或状态机）
    public void StartAttack()
    {
        if (isDead) return; // 死亡后不能攻击

        hasAttacked = false;

        UpdateAttackAreaPosition();
    }

    // 动画事件调用 - 造成伤害的时刻
    public void OnAttackHit()
    {
        if (hasAttacked || isDead) return;

        if (AttackPoint == null)
        {
            Debug.LogError("AttackPoint 为空！");
            return;
        }

        // 检测攻击范围内的所有玩家
        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(
            AttackPoint.position,
            AttackAreaRadius,
            playerLayer
        );

        foreach (Collider2D player in hitPlayers)
        {
            if (player != null)
            {
                // 对玩家造成伤害
                player.GetComponent<PlayerHealth>()?.TakeDamage(damageAmount);
            }
        }

        hasAttacked = true;
    }

    // 怪物受到伤害的方法（当与玩家碰撞时调用）
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        ReduceHealth(damage);
    }

    // 减少血量
    void ReduceHealth(int damage)
    {
        if (hearts == null || hearts.Length == 0)
        {
            // 如果没有血条系统，直接死亡
            Die();
            return;
        }

        // 从右向左失活心形
        int damagedCount = 0;
        for (int i = 0; i < damage && i < hearts.Length; i++)
        {
            int heartIndex = hearts.Length - 1 - i;
            if (heartIndex >= 0 && heartIndex < hearts.Length && hearts[heartIndex] != null)
            {
                if (hearts[heartIndex].activeSelf)
                {
                    hearts[heartIndex].SetActive(false);
                    damagedCount++;

                    // 检查是否死亡
                    if (GetRemainingHearts() <= 0)
                    {
                        Die();
                        return;
                    }
                }
            }
        }
    }

    // 获取剩余心形数量
    int GetRemainingHearts()
    {
        int remaining = 0;
        foreach (GameObject heart in hearts)
        {
            if (heart != null && heart.activeSelf)
            {
                remaining++;
            }
        }
        return remaining;
    }

    // 怪物死亡
    void Die()
    {
        if (isDead) return;
        isDead = true;

        // 可以播放死亡动画、特效等
        if (anim != null)
        {
            anim.Play("Death");
        }

        // 禁用碰撞体
        if (GetComponent<Collider2D>() != null)
        {
            GetComponent<Collider2D>().enabled = false;
        }

        // 隐藏心形血条（可选）
        if (hearts != null)
        {
            foreach (GameObject heart in hearts)
            {
                if (heart != null) heart.SetActive(false);
            }
        }

        // 注意：这里不需要调用 SetActive(false)
        // HumanAttack 会调用 Eliminate()，或者可以取消注释下一行让怪物自己禁用
        // gameObject.SetActive(false);

        if (allMonsters.Contains(this))
        {
            allMonsters.Remove(this);
        }
        TryTriggerWin();
    }

    private static void TryTriggerWin()
    {
        if (isCheckingWin || isGameWinning || !canCheckWin) return;
        if (!hadMonstersThisRound) return;

        isCheckingWin = true;
        CheckAllMonstersDead();
        isCheckingWin = false;
    }

    // 检查所有怪物是否都已死亡
    private static void CheckAllMonstersDead()
    {
        allMonsters.RemoveAll(monster => monster == null);

        if (allMonsters.Count > 0 || isGameWinning) return;

        isGameWinning = true;
        canCheckWin = false;

        PauseMenu.ForceClose();
        Time.timeScale = 0f;

        if (UiManager.GetInstance() != null)
        {
            UiManager.GetInstance().ShowPanel<EndingPanel>("WinPanel", UiManager.E_UiLayer.Middle);
        }
    }

    // 触发器检测 - 当物体进入触发器时调用
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        // 检查冷却
        if (Time.time - lastAttackTime < attackCooldown)
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageAmount);
                lastAttackTime = Time.time;
            }
            else
            {
                Debug.LogError("玩家身上没有 PlayerHealth 脚本！");
            }
        }
    }

    // 触发器持续检测 - 当物体保持在触发器内时持续调用
    private void OnTriggerStay2D(Collider2D other)
    {
        // 这个方法每秒调用多次，配合冷却使用可以实现持续伤害
        if (isDead) return;

        if (Time.time - lastAttackTime < attackCooldown) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageAmount);
                lastAttackTime = Time.time;
            }
        }
    }

    // 触发器离开检测 - 当物体离开触发器时调用
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //Debug.Log("玩家离开怪物碰撞范围");
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (AttackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(AttackPoint.position, AttackAreaRadius);
        }
    }
}