using System.Collections;
using UnityEngine;

public class IntroPanel : MonoBehaviour
{
    public GameObject panel;
    public float segundos = 5f;

    IEnumerator Start()
    {
        if (panel != null) panel.SetActive(true);
        yield return new WaitForSeconds(segundos);
        if (panel != null) panel.SetActive(false);
    }
}