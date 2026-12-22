using UnityEngine;

public class EnemyHealthAngela : MonoBehaviour
{
    [SerializeField] int maxHealth = 100;

    private int currentHealth;
    private BarController healthBar;

    void Start()
    {
        currentHealth = maxHealth;

        healthBar = GetComponentInChildren<BarController>();

        healthBar.UpdateBar(currentHealth);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        healthBar.UpdateBar(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    public void Die()
    {
        Destroy(gameObject);
    }
}
