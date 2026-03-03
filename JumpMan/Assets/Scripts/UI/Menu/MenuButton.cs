using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuButton : MonoBehaviour
{

    [SerializeField] GameObject menuDestino;
    [SerializeField] GameObject primerBotonDestino;
    [SerializeField] AudioClip _audioButton;

    public void Open()
    {
        AudioManager.PlayAudio(_audioButton);
        if (_audioButton == null) Debug.LogWarning("No tengo puesto mi audio");
        FindObjectOfType<MenuNavigation>()
            .OpenMenu(menuDestino, primerBotonDestino);

    }


}
