
using UnityEngine;

public class EnemyHealth : MonoBehaviour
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
        /*if (EnemyCounterManager.Instance != null)
        {
            EnemyCounterManager.Instance.AddEnemyKilled();
        }

        if (GameSceneManager.Instance != null)
        {
            GameSceneManager.Instance.AddRobotKill(1);
        }*/

        Destroy(gameObject);
    }
}
