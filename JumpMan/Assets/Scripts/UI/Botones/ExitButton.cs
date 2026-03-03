using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


public class ExitButton : MonoBehaviour
{
    [SerializeField] AudioClip _audioButton;
    public void Exit()
    {
        AudioManager.PlayAudio(_audioButton);
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
Application.Quit();
#endif
    }
}
