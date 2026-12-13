using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    // Uso SerializeField para editar la vida maxima en el inspector manteniendola privada y segura
    [SerializeField] private float _maxHealth = 3f;
    private float _currentHealth;
    
    // Referencia opcional a la barra de vida del enemigo y al prefab de la explosion
    [SerializeField] private BarController _healthBar; 
    [SerializeField] private GameObject _explosionVFX;

    void Start()
    {
        // Inicializo la vida actual al maximo nada mas empezar
        _currentHealth = _maxHealth;
        
        // Compruebo si tengo una barra de vida asignada para configurarla y evitar errores si esta vacia
        if (_healthBar != null)
        {
            _healthBar._maxValue = _maxHealth;
            _healthBar.UpdateBar(_currentHealth);
        }
    }

    public void TakeDamage(float damage)
    {
        // Resto el dano recibido a mi vida actual
        _currentHealth -= damage;
        
        // Actualizo la interfaz visual de la barra si existe
        if (_healthBar != null) _healthBar.UpdateBar(_currentHealth);

        // Si mi vida llega a cero o menos, ejecuto la logica de muerte
        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Instancio el prefab de la explosion antes de destruir al enemigo:
        // - Instantiate: crea una copia del objeto en la escena en tiempo de ejecucion
        // - _explosionVFX: el prefab del efecto visual que quiero crear (el que)
        // - transform.position: mis coordenadas exactas al morir (el donde)
        // - Quaternion.identity: lo crea sin ninguna rotacion, en 0,0,0 (como viene)
        if (_explosionVFX != null)
            Instantiate(_explosionVFX, transform.position, Quaternion.identity);

        // Destruyo el objeto del enemigo de la escena
        Destroy(gameObject);
    }

}
