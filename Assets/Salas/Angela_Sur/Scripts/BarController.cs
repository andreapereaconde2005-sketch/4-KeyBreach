using UnityEngine;
using UnityEngine.UI;

public class BarController : MonoBehaviour
{
    private Slider _bar;
    public float _maxValue;

    void Awake()
    {
        _bar = GetComponent<Slider>();
    }

    public void UpdateBar(float points)
    {
        _bar.value = points / _maxValue;
    }
}