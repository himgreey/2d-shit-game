using UnityEngine;

public class HumanAttack : MonoBehaviour
{
    [Header("攻击设置")]
    public Transform AttackPoint;
    public float AttackAreaRadius = 1.5f;
    public LayerMask enemyLayer;

    private Animator animator;
    private bool hasAttacked;

    void Start()
    {
        animator = GetComponent<Animator>();

        // 如果没有手动设置 AttackPoint，自动查找
        if (AttackPoint == null)
        {
            AttackPoint = transform.Find("AttackPoint");
            if (AttackPoint == null)
            {
                Debug.LogError("找不到 AttackPoint！请在 Inspector 中手动赋值");
            }
        }
    }

    // 由外部调用（比如按攻击键时）
    public void StartAttack()
    {
        hasAttacked = false;
    }

    // 动画事件调用
    public void OnAttackHit()
    {
        if (hasAttacked) return;

        if (AttackPoint == null)
        {
            Debug.LogError("AttackPoint 为空！");
            return;
        }

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(
            AttackPoint.position,
            AttackAreaRadius,
            enemyLayer
        );

        foreach (Collider2D enemy in hitEnemies)
        {
            if (enemy != null)
            {
                MonsterAttack monster = enemy.GetComponent<MonsterAttack>();
                if (monster != null)
                {
                    monster.Eliminate();
                }
                else
                {
                    enemy.gameObject.SetActive(false);
                }
            }
        }

        MusicManager.GetInstance().PlaySound(MusicManager.SfxPlayerAttack);
        hasAttacked = true;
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