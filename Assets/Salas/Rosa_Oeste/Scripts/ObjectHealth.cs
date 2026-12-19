using UnityEngine;

public class ObjectiveObjectHealth : MonoBehaviour
{
    [SerializeField] float _health = 100f; //Vida del objeto

    //MÉTODO QUE QUITA VIDA AL OBJETO 
    public void TakeDamage(float damage)
    {
        Debug.Log("El objeto ha recibido daño");

        _health -= damage;

         Debug.Log("Vida restante: " + _health);

        if (_health <= 0)
        {
            //LevelObjectivesController objectives = FindAnyObjectByType<LevelObjectivesController>();

            //if (objectives != null)
            //{
                //objectives.ObjectDestroyed(); //Cuando la vida del objeto llega a 0, avisamos de que lo hemos destruido
            //}
            Debug.Log("¡Objeto destruido!");
            Destroy(gameObject);
        }
    }
}

