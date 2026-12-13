using UnityEngine;

public class CanvasRotationController : MonoBehaviour
{
    // Se ejecuta una sola vez al empezar, pero aqui no necesito inicializar nada
    void Start()
    {
        
    }

    // Se ejecuta constantemente en cada fotograma del juego
    void Update()
    {
        // Igualo la rotacion de este Canvas (la barra de vida) a la misma rotacion que tiene la camara principal
        // Asi consigo que la barra de vida mire siempre de frente a la pantalla y no gire de lado cuando el enemigo se da la vuelta
        this.transform.rotation = Camera.main.transform.rotation; 
    }
}

