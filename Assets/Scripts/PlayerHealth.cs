using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("血条设置")]
    public string heartFolderPath = "heartbar";
    private GameObject[] hearts;

    [Header("受伤效果")]
    public float damageFlashDuration = 0.2f; // 变红持续时间
    private SpriteRenderer[] player;
    private Color[] originalColors; // 存储每个部分的原始颜色

    private int currentHealth = 3;
    private bool isDead = false;
    private Coroutine flashCoroutine = null; // 用于管理闪烁协程

    void Start()
    {
        FindHeartBar();
        player = GetComponentsInChildren<SpriteRenderer>();

        // 保存每个SpriteRenderer的原始颜色
        originalColors = new Color[player.Length];
        for (int i = 0; i < player.Length; i++)
        {
            if (player[i] != null)
            {
                originalColors[i] = player[i].color;
            }
        }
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
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        MusicManager.GetInstance().PlaySound(MusicManager.SfxBeingHurt);

        // 触发受伤闪烁效果
        DamageFlash();

        // 更新心形显示
        UpdateHeartDisplay();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void DamageFlash()
    {
        // 如果已经有闪烁协程在运行，先停止它
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        // 开始新的闪烁协程
        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        // 变红
        for (int i = 0; i < player.Length; i++)
        {
            if (player[i] != null)
            {
                player[i].color = Color.red;
            }
        }

        // 等待指定时间
        yield return new WaitForSeconds(damageFlashDuration);

        // 恢复原始颜色
        for (int i = 0; i < player.Length; i++)
        {
            if (player[i] != null && i < originalColors.Length)
            {
                player[i].color = originalColors[i];
            }
        }

        flashCoroutine = null;
    }

    void UpdateHeartDisplay()
    {
        if (hearts == null) return;

        // 根据当前血量显示心形
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
            {
                hearts[i].SetActive(i < currentHealth);
            }
        }
    }

    public void ResetForNewRound()
    {
        StopAllCoroutines();
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        isDead = false;
        currentHealth = 3;
        UpdateHeartDisplay();

        if (player != null)
        {
            for (int i = 0; i < player.Length; i++)
            {
                if (player[i] != null && i < originalColors.Length)
                {
                    player[i].color = originalColors[i];
                }
            }
        }
    }

    void Die()
    {
        isDead = true;
        PauseMenu.ForceClose();
        Time.timeScale = 0f;
        MonsterAttack.PauseWinCheck();

        if (UiManager.GetInstance() != null)
        {
            UiManager.GetInstance().ShowPanel<EndingPanel>("LostPanel", UiManager.E_UiLayer.Middle);
        }

        // 如果有闪烁协程，停止它
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            // 确保恢复颜色
            for (int i = 0; i < player.Length; i++)
            {
                if (player[i] != null && i < originalColors.Length)
                {
                    player[i].color = originalColors[i];
                }
            }
        }
    }
}