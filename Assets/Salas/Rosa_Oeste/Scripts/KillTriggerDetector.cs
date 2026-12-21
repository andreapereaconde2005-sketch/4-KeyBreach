using UnityEngine;

public class KillTriggerDetector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //MÉTODO QUE DETECTA COLISIÓN
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Se ha detectado el trigger!");

        if(other.gameObject.tag == "Player")
        //if(other.transform.root.CompareTag("Player")) 
        {
            PlayerCollisionManager playerCollisionManager = other.gameObject.GetComponent<PlayerCollisionManager>();
            playerCollisionManager.ProcessHit();
        }
    }
}
