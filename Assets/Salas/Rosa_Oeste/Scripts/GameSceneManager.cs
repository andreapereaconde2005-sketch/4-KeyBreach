using UnityEngine;

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance; //Atributo que es un objeto de su propio tipo
    /*
    Esto se llama patron singleton, asi nos aseguramos de que jamas se cree mas de una 
    instancia de esta clase. Quiero una sola al principio del juego y que esta persista.
    Aqui meto todas las cosas que quiero que unity recuerde entre escenas.
    */

    public int points; //Aqui guardamos puntuacion que va adquiriendo el jugador

    //METODO PARECIDO AL START(), ES OTRO CALLBACK
    //Es como un constructor inicial, pero se llama primero a toos los awakes y luego los starts
    void Awake()
    {
        //Comprobamos si instancia vacia (lo estara la primera vez)
        if (Instance == null)
        {
            Instance = this;
            points = 0;
            DontDestroyOnLoad(gameObject); //Con este comando indico a unity que no destruya el objeto al cambiar de escena
        }
        else
        { // Si ya habia creado la instancia, destruyo esta porque solo quiero una
            Destroy(gameObject); 
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
