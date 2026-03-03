using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class NuevaPartidaButton : MonoBehaviour
{
    [SerializeField] AudioClip _audioButton;
    public void IniciarPartida()
    {
        AudioManager.StopAll();
        AudioManager.PlayAudio(_audioButton);
        Main.levelManager.ChangeLevel(NombreNiveles.N_1_1);
    }
}
