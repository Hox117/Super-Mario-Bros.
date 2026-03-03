using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToScoreTable : MonoBehaviour
{
    [SerializeField] AudioClip _audioButton;
    public void goScoreTable()
    {
        AudioManager.StopAll();
        AudioManager.PlayAudio(_audioButton);
        Main.levelManager.ChangeZone(NombreNiveles.ScoreScreen);
    }
}
