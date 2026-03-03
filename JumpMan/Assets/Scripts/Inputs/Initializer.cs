using UnityEngine;

/// <summary>
/// Establece que controles activar al inicio de una Escena
/// Establece la musica que suena en la escena
/// </summary>
public class Initializer : MonoBehaviour
{
    [SerializeField] bool _UI = false;
    [SerializeField] AudioClip _cancion;
    private void Awake()
    {
        if (!_UI)
            InputManager.SwitchMap(InputManager.Actions.Mario);
        else
            InputManager.SwitchMap(InputManager.Actions.UI);

        AudioManager.PlaySong(_cancion);
    }
}
