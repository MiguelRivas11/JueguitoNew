using UnityEngine;

public class DamageReceiverPlayer : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 1;
    private int currentHealth;

    private Rigidbody2D rb2D;
    private Animator animator;

    private void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();

        currentHealth = maxHealth;
        UIManager.Instance.UpdateHealth(currentHealth, maxHealth);
    }

    public void ApplyDamage(int amount, bool applyForceOrNot, bool applyHitAnimation, Vector2 hitDirection)
    {

        currentHealth -= amount;
        UIManager.Instance.UpdateHealth(currentHealth,maxHealth);

        if (applyForceOrNot)
        {
            GetComponent<Player>().canMove = false;
            rb2D.AddForce(hitDirection.normalized * 5, ForceMode2D.Impulse);
            Invoke("ResetMovement", 0.1f);
        }

        if (applyHitAnimation)
        {
            animator.SetTrigger("Hit");
        }

        if (currentHealth <= 0)
        {
            //Reset Level
        }
      
    }
    void ResetMovement()
    {
        GetComponent<Player>().canMove = true;
    }

}
