using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float _health = 1f;

    //[SerializeField] BarController _healthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //_healthBar.UpdateBar(_health); //Actualizamos la barra del enemigo al empezar el juego
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(float damage)
    {
        _health -= damage;

        //_healthBar.UpdateBar(_health); //Actualizamos la barra de vida cuando hacemos daño al enemigo.

        if (_health <= 0) //Cuando el enemigo muere
        {
            LevelObjectivesController objectives = FindAnyObjectByType<LevelObjectivesController>(); //Buscamos un controlador de onjetivos

            /*if(objectives != null) //Si lo hemos encontrado
            {
                objectives.EnemyKilled(); //Avisamos al controlador de que hemos eliminado un enemigo
            }*/

            Destroy(gameObject);
        }
    }
}