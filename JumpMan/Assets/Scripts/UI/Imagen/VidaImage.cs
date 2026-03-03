using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Muestra una imagen correspondiente al estado del jugador
/// </summary>
public class VidaImage : MonoBehaviour
{
    
    void Start()
    {
        Main.eventManager.cambioEstado.AddListener(cambioEstado);
        cambioEstado();
    }

    void cambioEstado()
    {
        if (Main.GameManager.MarioState == EstadosMario.Fire)
        GetComponent<Animator>().SetInteger("State", 2);
        else
            GetComponent<Animator>().SetInteger("State", 0);
    }
}
