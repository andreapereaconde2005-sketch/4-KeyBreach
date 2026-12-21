using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] Vector3 rotationSpeed = new Vector3(0f, 90f, 0f);
    [SerializeField] Space relativeTo = Space.Self;

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime, relativeTo);
    }
}