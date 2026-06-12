using UnityEngine;

public class humanaction : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 5f;
    private Rigidbody2D rb;
    private Collider2D c2;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        c2 = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        float faceNum = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(moveInput * speed, rb.velocity.y);
        if(moveInput != 0)
        {
            animator.SetInteger("isRunning", 1);
        }
        else
        {
            animator.SetInteger("isRunning", 0);
        }
        if (faceNum != 0)
        {
            transform.localScale = new Vector3(faceNum * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(rb.velocity.y) < 0.001f)
        {
            rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
            MusicManager.GetInstance().PlaySound(MusicManager.SfxJump);
        }

        if (Input.GetKey(KeyCode.Mouse0))
        {
            animator.SetTrigger("attack");
        }
        else
        {
            animator.ResetTrigger("attack");
        }
            /*if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                Vector3 rotation = sword.transform.localEulerAngles;
                rotation.z = -80; 
                sword.transform.localEulerAngles = rotation;

                // 可选：延迟后归零（需要协程）
                StartCoroutine(ResetSwordRotation());
            }*/
        }

    /*System.Collections.IEnumerator ResetSwordRotation()
    {
        yield return new WaitForSeconds(0.1f);  // 等待 0.1 秒

        Vector3 rotation = sword.transform.localEulerAngles;
        rotation.z = 0;
        sword.transform.localEulerAngles = rotation;
    }*/
}

