using UnityEngine;

public class PlayerCollisionManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //MÉTODO QUE DECIDE QUÉ HACER CUANDO UN JUGADOR COLISIONA
    internal void ProcessHit()
    {
        LevelController levelController = FindAnyObjectByType<LevelController>(); //Busca un level controller en la escena
        levelController.TriggerReloadLevel(); //Llama al método de recargar nivel en level controller
    }
}
