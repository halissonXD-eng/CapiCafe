using TMPro;
using UnityEngine;

public class GameClock : MonoBehaviour
{
   [SerializeField] private int hora = 6;
    [SerializeField] private int minuto = 0;
    [SerializeField] private int minutosPorTick = 10;
    [SerializeField] private float segundosPorTick = 1f;
    [SerializeField] private TMP_Text texto;

    private float temporizador;

    private void Update()
    {
        temporizador += Time.deltaTime;

        if (temporizador >= segundosPorTick)
        {
            temporizador -= segundosPorTick;
            Avanzar();
        }
    }

    private void Avanzar()
    {
        minuto += minutosPorTick;

        if (minuto >= 60)
        {
            minuto -= 60;
            hora++;
        }

        if (hora >= 24)
            hora = 0;

        texto.text = $"{hora:00}:{minuto:00}";
    }
}
