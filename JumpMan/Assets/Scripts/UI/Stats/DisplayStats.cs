using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Muestra las stats en tiempo real y cuenta el tiempo transcurrido por nivel
/// </summary>
public class DisplayStats : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI VidasDisplay;
    [SerializeField] private TextMeshProUGUI PointsDisplay;
    [SerializeField] private TextMeshProUGUI MonedasDisplay;
    [SerializeField] private TextMeshProUGUI TiempoDisplay;
    
    int contador = 0;

    bool Loading = false;
    void Start()
    {
        Main.eventManager.manageVidas.AddListener(DisplayLives);
        Main.eventManager.managePoints.AddListener(DisplayPoints);
        Main.eventManager.manageMonedas.AddListener(DisplayMonedas);
        Main.eventManager.LoadingScene.AddListener(Die);
        Main.eventManager.InicioVictoria.AddListener(contar);
        Main.eventManager.StopDisplay.AddListener(StopDisplay);

        contador = Main.GameManager.contador;
        DisplayLives();
        DisplayPoints();
        DisplayMonedas();
        DisplayTiempo();

        StartCoroutine(waitforSecond());

        
    }
   
    void StopDisplay()
    {
        Loading = true;
        StopCoroutine(waitforSecond());
    }
    void DisplayLives()
    {
        if (!Loading&& Main.GameManager.Vidas >=0)
        VidasDisplay.text = ("x "+ Main.GameManager.Vidas.ToString("D2")); 
        else if (!Loading)
        {
            VidasDisplay.text = ("Game Over");
        }
        
    }

    void DisplayPoints()
    {
        if (!Loading)
        PointsDisplay.text = Main.GameManager.Puntos.ToString("D6");
        
    }

    void DisplayMonedas()
    {
        if (!Loading)
        MonedasDisplay.text = ("x " + Main.GameManager.Monedas.ToString("D2"));
    }

    void DisplayTiempo()
    {
        if (!Loading && TiempoDisplay != null)
            TiempoDisplay.text = (400 - contador).ToString() ;
        
    }

    void Die()
    {
        StopAllCoroutines();
        Main.GameManager.ChangeTotalTime(contador);
    }
    void contar()
    {
        Die();
        StartCoroutine(contarPuntos());
    }
    IEnumerator contarPuntos()
    {
        
        while (contador < 400)
        {
            yield return new WaitForSecondsRealtime(0.01f);

            contador++;
            Main.GameManager.ChangePoints(50);

            DisplayTiempo();
            DisplayPoints();
        }
    }
 

    IEnumerator waitforSecond()
    {
        yield return new WaitForSeconds(1);
        contador++;
        DisplayTiempo();

        if (contador <= 0)
        {
            FindObjectOfType<PlayerController>().InstaKill();
        }
        StartCoroutine(waitforSecond());
    }
}
