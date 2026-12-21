using UnityEngine;

public class ObjectiveObjectHealth : MonoBehaviour
{
    [SerializeField] float _health = 100f; //Vida del objeto

    //Objetos soltados al destruir 
    [SerializeField] GameObject _dropPrefab; //Coco, llave... se añade el prefab directamente en Unity
    [SerializeField] Vector3 _dropOffset = new Vector3(0f, 1f, 0f); //Dónde aparece el objeto dropeado respecto al destruido

    private bool _isDead = false; //Para que suelte el objeto al destruirse, no uno con cada disparo.

    //MÉTODO QUE QUITA VIDA AL OBJETO 
    public void TakeDamage(float damage)
    {
        if (_isDead) return;
        
        _health -= damage;
        Debug.Log(name + "El objeto ha recibido daño. Vida restante " + _health);

        if (_health <= 0)
        {
            _isDead = true;

            if(_dropPrefab != null)
            {
                Instantiate(_dropPrefab, transform.position + _dropOffset, Quaternion.identity);
            }

            Debug.Log("¡" + name + " destruido!");
            Destroy(gameObject);
        }
    }
}

