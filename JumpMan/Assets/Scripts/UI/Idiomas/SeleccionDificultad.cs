using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SeleccionDificultad : MonoBehaviour
{
    
    private GameObject[] hijos;
    [SerializeField] AudioClip _audioButton;
    private void Start()
    {
        hijos = new GameObject[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            hijos[i] = transform.GetChild(i).gameObject;
        }
        Seleccion(1);
    }
    public void facil()
    {
        Main.configuration.ChangeDificultad(Dificultad.Facil);
        Seleccion(0);
    }
    public void Normal()
    {
        Main.configuration.ChangeDificultad(Dificultad.Normal);
        Seleccion(1);
    }

    public void Dificil()
    {
        Main.configuration.ChangeDificultad(Dificultad.Dificil);
        Seleccion(2);
    }

   

    void Seleccion(int numHijo)
    {
        AudioManager.PlayAudio(_audioButton);
        for (int i = 0; i < hijos.Length; i++)
        {
            if (i == numHijo)
                hijos[i].GetComponent<TextMeshProUGUI>().color = Color.yellow; // Hijo seleccionado activo
            else
                hijos[i].GetComponent<TextMeshProUGUI>().color = Color.white; // Los demás inactivos
        }
    }
}
