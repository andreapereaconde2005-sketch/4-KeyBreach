
using UnityEngine;

public class LevelObjectivesController : MonoBehaviour
{
    [SerializeField] GameObject[] _platforms; //Plataformas que queremos que aparezcan al cumplir los objetivos

    private int _enemiesKilled = 0; //Contador de enemigos eliminados
    private bool _objectDestroyed = false; //Variable que indica si hemos destruido la hucha
    private bool _objectivesCompleted = false; //Variable que indica si hemos cumplido los objetivos

    public void CheckScore()
    {
        if (GameSceneManager.Instance.points >= 10)
        {
            CheckObjectives(); //Si hemos conseguido 10 galletas o más, llama a checkear
        }
    }

    //MÉTODO QUE AUMENTA CONTADOR DE ENEMIGOS ELIMINADOS Y COMPRUEBA SI HEMOS CUMPLIDO EL OBJETIVO
    public void EnemyKilled()
    {
        _enemiesKilled++;
        CheckObjectives(); //Cada vez que matamos a un enemigo, llama a checkear
    }

    //MÉTODO QUE INDICA QUE HEMOS DESTRUIDO LA HUCHA Y COMPRUEBA SI HEMOS CUMPLIDO LOS OBJETIVOS
    public void ObjectDestroyed()
    {
        _objectDestroyed = true;
        CheckObjectives();
    }

    //MÉTODO QUE COMPRUEBA TODOS LOS OBJETIVOS Y, SI SE CUMPLIERON, ACTIVA LAS PLATAFORMAS PARA PODER AVANZAR
    private void CheckObjectives()
    {
        if (GameSceneManager.Instance.points >= 10 && _enemiesKilled >= 5 && _objectDestroyed)
        {
            if (_objectivesCompleted) return;

            _objectivesCompleted = true;

            foreach (GameObject platform in _platforms)
            {
                platform.SetActive(true);
            }
        }
    }
}

