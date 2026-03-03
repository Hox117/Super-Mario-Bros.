using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Llamado desde el fin de la animación de la bandera, inicia la animación de mario dirigiendose al castillo
/// </summary>
public class End : StateMachineBehaviour
{

    [SerializeField] AudioClip _cancionFinNivel;
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        FindAnyObjectByType<PlayerController>().QuitarAnimacionBandera();
        Main.eventManager.InicioVictoria.Invoke();
        AudioManager.PlayAudio(_cancionFinNivel);
    }

  
}
