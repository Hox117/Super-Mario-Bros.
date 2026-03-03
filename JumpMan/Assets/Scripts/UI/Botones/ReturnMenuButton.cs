using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReturnMenuButton : MonoBehaviour
{
    [SerializeField] AudioClip _audioButton;
  public void Return()
    {
        AudioManager.StopAll();
        AudioManager.PlayAudio( _audioButton );
        Main.GameManager.ResetStats();
        Main.levelManager.ChangeZone(NombreNiveles.Menu);

    }
}
