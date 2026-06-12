using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireTrigger : MonoBehaviour
{
    [Header("碰撞体设置")]
    public BoxCollider2D damageCollider; // 拖拽对应的 DamageCollider 游戏对象
    public BoxCollider2D activationTrigger; // 当前物体的 BoxCollider2D

    [Header("伤害设置")]
    public int damageAmount = 1;
    public float attackCooldown = 0.8f;

    [Header("血条设置")]
    public string heartFolderPath = "heartbar";
    public GameObject[] hearts;

    private bool isDead = false;
    private float lastAttackTime = -999f;

    void Start()
    {
        FindHeartBar();

        // 获取当前物体的 BoxCollider2D 作为 activationTrigger
        if (activationTrigger == null)
        {
            activationTrigger = GetComponent<BoxCollider2D>();
            if (activationTrigger == null)
            {
                Debug.LogError($"{gameObject.name} 缺少 BoxCollider2D 组件！");
                return;
            }
        }

        // 配置 activationTrigger
        activationTrigger.isTrigger = true;
        activationTrigger.enabled = true;

        // 配置 damageCollider
        if (damageCollider != null)
        {
            damageCollider.isTrigger = true;
            damageCollider.enabled = false; // 初始禁用
        }
        else
        {
            Debug.LogError($"{gameObject.name} 没有指定 damageCollider！");
        }
    }

    void Update()
    {
        if (isDead) return;

        // 如果伤害碰撞体激活，检测玩家
        if (damageCollider != null && damageCollider.enabled)
        {
            // 检查冷却时间
            if (Time.time - lastAttackTime >= attackCooldown)
            {
                Collider2D[] colliders = Physics2D.OverlapBoxAll(damageCollider.bounds.center, damageCollider.bounds.size, 0f);
                foreach (Collider2D col in colliders)
                {
                    if (col.CompareTag("Player"))
                    {
                        DealDamageToPlayer(col);
                        break; // 每次冷却只造成一次伤害
                    }
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        if (other.CompareTag("showFace"))
        {
            ActivateDamageCollider();
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isDead) return;

        if (other.CompareTag("showFace"))
        {
            if (damageCollider != null && !damageCollider.enabled)
            {
                ActivateDamageCollider();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (isDead) return;

        if (other.CompareTag("showFace"))
        {
            DeactivateDamageCollider();
        }
    }

    void ActivateDamageCollider()
    {
        if (damageCollider != null && !damageCollider.enabled && !isDead)
        {
            damageCollider.enabled = true;
        }
    }

    void DeactivateDamageCollider()
    {
        if (damageCollider != null && damageCollider.enabled)
        {
            damageCollider.enabled = false;
        }
    }

    void DealDamageToPlayer(Collider2D player)
    {
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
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

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        ReduceHealth(damage);
    }

    // 减少血量（参考 MonsterAttack 的逻辑）
    void ReduceHealth(int damage)
    {
        if (hearts == null || hearts.Length == 0)
        {
            Debug.LogError("心形数组未初始化！");
            return;
        }

        // 从右向左失活心形（参考 MonsterAttack）
        for (int i = 0; i < damage && i < hearts.Length; i++)
        {
            int heartIndex = hearts.Length - 1 - i;
            if (heartIndex >= 0 && heartIndex < hearts.Length && hearts[heartIndex] != null)
            {
                if (hearts[heartIndex].activeSelf)
                {
                    hearts[heartIndex].SetActive(false);

                    // 检查是否死亡（参考 MonsterAttack）
                    if (heartIndex == 0 || GetRemainingHearts() <= 0)
                    {
                        Die();
                    }
                    break; // 一次只失活一颗心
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

    // 火焰死亡（参考 MonsterAttack）
    void Die()
    {
        if (isDead) return;

        isDead = true;

        // 关闭伤害碰撞体
        if (damageCollider != null)
        {
            damageCollider.enabled = false;
        }


        Destroy(gameObject, 1f);
    }

    void FindHeartBar()
    {
        GameObject heartFolder = GameObject.Find(heartFolderPath);
        if (heartFolder == null)
        {
            Debug.LogError($"找不到 {heartFolderPath} 文件夹！");
            return;
        }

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

    void OnDrawGizmosSelected()
    {
        if (damageCollider != null)
        {
            Gizmos.color = damageCollider.enabled ? Color.red : Color.gray;
            Gizmos.DrawWireCube(damageCollider.bounds.center, damageCollider.bounds.size);
        }

        if (activationTrigger != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(activationTrigger.bounds.center, activationTrigger.bounds.size);
        }
    }
}