using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] Image[] _livesBar;
    [Range(0,3)] public int _lives;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateLivesBar(); //Actualizamos las vidas nada más empezar el juego porque si no no aparecerán bien hasta que no recibamos un impacto
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void UpdateLivesBar()
    {
        for(int i=0; i<_livesBar.Length; i++)
        {
            if(i<_lives)
            {
              _livesBar[i].gameObject.SetActive(true);  
            }
            else
            {
                _livesBar[i].gameObject.SetActive(false);
            }
        }
    }

    //HECHO POR CHATTY
    public void TakeDamage(float damage)
    {
        _lives--; //Restamos una vida
        if (_lives < 0) _lives = 0; //Saturamos en 0 (las vidas no pueden ser negativas)
        UpdateLivesBar(); //Actualizamos para que se vea el cambio gráficamente

        //Si las vidas llegan a 0, reiniciamos el nivel
         if (_lives == 0)
        {
            LevelController levelController = FindAnyObjectByType<LevelController>();

            if (levelController != null)
            {
                levelController.TriggerReloadLevel(); //Reiniciamos el nivel
            }
        }
    }
}
