using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 3f;
    private float _currentHealth;
    
    [SerializeField] private BarController _healthBar; 
    [SerializeField] private GameObject _explosionVFX;
    // Puntos que sumo al marcador del jugador cuando me derrota
    [SerializeField] private int _puntosAlMorir = 15;

    void Start()
    {
        _currentHealth = _maxHealth;
        
        if (_healthBar != null)
        {
            _healthBar._maxValue = _maxHealth;
            _healthBar.UpdateBar(_currentHealth);
        }
    }

    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
        if (_healthBar != null) _healthBar.UpdateBar(_currentHealth);

        if (0f >= _currentHealth)
        {
            Die();
        }
    }

    // Devuelvo mi porcentaje de vida actual (de 0 a 1) para que EnemyNavigator sepa si debo huir
    public float GetHealthPercentage()
    {
        return _currentHealth / _maxHealth;
    }

    // Regenero mi vida poco a poco mientras huyo en walk_away y actualizo mi barra visual
    public void RegenerateHealth(float amount)
    {
        _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
        if (_healthBar != null) _healthBar.UpdateBar(_currentHealth);
    }

    private void Die()
    {
        if (_explosionVFX != null)
            Instantiate(_explosionVFX, transform.position, Quaternion.identity);

        // Sumo los puntos en el ScoreBoardManager si existe en la escena
        ScoreBoardManager scoreManager = FindAnyObjectByType<ScoreBoardManager>();
        if (scoreManager != null) scoreManager.IncreaseScore(_puntosAlMorir);

        Destroy(gameObject);
    }
}
