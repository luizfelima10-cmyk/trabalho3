using UnityEngine;
using UnityEngine.UI;

public class BarraVida : MonoBehaviour
{
    public Slider slider;

    public void DefinirVidaMaxima(int vida)
    {
        slider.maxValue = vida;
        slider.value = vida;
    }

    public void AtualizarVida(int vida)
    {
        slider.value = vida;
    }
}