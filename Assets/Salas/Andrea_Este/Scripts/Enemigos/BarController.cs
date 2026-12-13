using UnityEngine;
using UnityEngine.UI;


public class BarController : MonoBehaviour
{
    // Guardo aqui la referencia al componente Slider de la interfaz que dibuja la barra
    private Slider _bar;

    // Almaceno la vida maxima del enemigo para poder calcular el porcentaje de barra llena
    public float _maxValue;

    // Uso Awake porque se ejecuta antes que Start, asi me aseguro de tener el Slider listo antes de que EnemyHealth lo llame
    void Awake()
    {
        // Busco y guardo el componente Slider que esta pegado a este mismo objeto
        _bar = GetComponent<Slider>();
    }

    // Creo este metodo publico para que EnemyHealth me pase la vida actual cada vez que reciba dano
    public void UpdateBar(float points)
    {
        // Por seguridad, si por algun motivo _bar estuviera vacio, lo vuelvo a buscar
        if (_bar == null) _bar = GetComponent<Slider>();

        // Compruebo que la vida maxima sea mayor que cero (para no dividir por cero) y que el Slider exista
        if (_maxValue > 0 && _bar != null)
        {
            // Divido la vida actual entre la maxima para sacar un valor entre 0 y 1 y actualizar el relleno de la barra
            _bar.value = points / _maxValue;
        }
    }
}
