using UnityEngine;
using UnityEngine.UI; // Necesario para poder trabajar con componentes de interfaz como Image

public class PlayerHealth : MonoBehaviour
{
    // Array donde guardo las imagenes de los iconos de vida de la interfaz
    [SerializeField] private Image[] _livesBar;
    
    // Limito el valor de las vidas entre 0 y 3 en el inspector usando Range
    [Range(0, 3)] public int _lives = 3;
    
    // Referencia al controlador que gestiona el reinicio o cambio de nivel
    private LevelController _levelController;

    void Start()
    {
        // Igualo mis vidas iniciales a la cantidad de iconos que tenga configurados en el array
        _lives = _livesBar.Length;
        
        // Busco automaticamente el LevelController en la escena para no tener que asignarlo a mano
        _levelController = FindAnyObjectByType<LevelController>();
        
        // Actualizo la interfaz nada mas empezar para asegurarme de que se muestren todas las vidas
        UpdateLivesBar();
    }

    public void TakeDamage(int damage)
    {
        // Resto el daño recibido y me aseguro de que el contador nunca sea negativo
        _lives -= damage;
        if (_lives < 0) _lives = 0;
        
        // Refresco los iconos de la pantalla tras recibir el golpe
        UpdateLivesBar();

        // Si me quedo sin vidas y existe un controlador de nivel, reinicio la escena
        if (_lives <= 0 && _levelController != null)
        {
            _levelController.TriggerReloadLevel();
        }
    }

    void UpdateLivesBar()
    {
        // Recorro todos los iconos de vida uno por uno
        for (int i = 0; i < _livesBar.Length; i++)
        {
            // Activo el icono solo si su posicion en la lista es menor que mis vidas actuales
            // Ejemplo: si tengo 2 vidas, se activan los indices 0 y 1, y se apaga el 2
            _livesBar[i].gameObject.SetActive(i < _lives);
        }
    }


    // Se ejecuta si choco fisicamente contra el enemigo (Collider normal)
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Pongo _lives para morir al instante al tocarlo
            TakeDamage(_lives); //si quiero solo perder una vida, pondria 1
        }
    }

    // Se ejecuta por si el Collider del enemigo estuviera marcado como Is Trigger
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(_lives);
        }
    }

}
