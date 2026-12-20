
using UnityEngine;

public class LevelObjectivesController : MonoBehaviour
{
    [SerializeField] GameObject[] _walls; //Paredes invisibles que queremos que desaparezcan al cumplir los objetivos

    private bool _hasCoconut = false; //Variable que indica si hemos cogido el coco
    private bool _hasKey = false; //Variable que indica si hemos cogido la llave
    
    public bool HasKey => _hasKey; // La puerta lo consulta para saber si puede abrirse

    // Se llama al recoger el coco
    public void CoconutCollected()
    {
        if (_hasCoconut) return; // Por si se llamara dos veces
        _hasCoconut = true;

        Debug.Log("¡Coco conseguido! Se quitan las paredes invisibles");

        foreach (GameObject wall in _walls)
        {
            if (wall != null) wall.SetActive(false); //Desactiva las paredes cuando hemos cogido el coco
        }
    }

    // Se llama al recoger la llave
    public void KeyCollected()
    {
        _hasKey = true;
        Debug.Log("¡Llave conseguida! Ya puedes cruzar la puerta");
    }
}

