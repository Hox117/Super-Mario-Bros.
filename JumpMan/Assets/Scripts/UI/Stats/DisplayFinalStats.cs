using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Clase que muestra las estadísticas finales
/// </summary>
public class DisplayFinalStats : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI puntos;
    [SerializeField] private TextMeshProUGUI tiempoTotal;

    private void Start()
    {
        puntos.text = Main.GameManager.PuntosTotales.ToString();
        Debug.Log(Main.GameManager.TiempoTotal);
        tiempoTotal.text = Main.GameManager.TiempoTotal.ToString();
    }
}
