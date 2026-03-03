using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Gestiona la pausa del juego y muestra un menú
/// </summary>
public class PausePanel : MonoBehaviour
{
    private bool Active = true;
    private Button[] buttons; // Todos los botones del menú
    private int selectedIndex = 0; // Índice del botón actualmente seleccionado

    private void Start()
    {
        buttons = GetComponentsInChildren<Button>();

        // Suscribirse a eventos usando métodos nombrados
        InputManager.Actions.Mario.Pause.performed += OnTogglePause;
        InputManager.Actions.UI.Pause.performed += OnTogglePause;
        InputManager.Actions.UI.Cancel.performed += OnTogglePause;

        InputManager.Actions.UI.PauseDown.performed += OnPauseDown;
        InputManager.Actions.UI.PauseUp.performed += OnPauseUp;
        InputManager.Actions.UI.Advance.performed += OnAdvance;

        TogglePause(); // estado inicial

        // Suscribirse a eventos de cambio de escena
        Main.eventManager.LoadingScene.AddListener(WhenLoad);
        Main.eventManager.StopDisplay.AddListener(WhenLoad);
        Main.eventManager.StopPause.AddListener(WhenLoad);
    }

    // ----------------- Métodos de Input -----------------
    private void OnTogglePause(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    private void OnPauseDown(InputAction.CallbackContext context)
    {
        ChangeButton(1); // 1 significa bajar
    }

    private void OnPauseUp(InputAction.CallbackContext context)
    {
        ChangeButton(-1); // -1 significa subir
    }

    private void OnAdvance(InputAction.CallbackContext context)
    {
        ActivateButton();
    }

    // ----------------- Funcionalidad del menú -----------------
    public void TogglePause()
    {
        Active = !Active;
        

        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(Active);
        }

        if (Active)
        {
            selectedIndex = 0; // siempre selecciona el primer botón
            InputManager.SwitchMap(InputManager.Actions.UI);

            if (EventSystem.current != null && buttons.Length > 0)
                EventSystem.current.SetSelectedGameObject(buttons[selectedIndex].gameObject);

            Time.timeScale = 0;

            AudioListener.pause = true;
        }
        else
        {
            InputManager.SwitchMap(InputManager.Actions.Mario);
            Time.timeScale = 1f;

            AudioListener.pause = false;
        }
    }

    private void ChangeButton(int direction)
    {
        if (buttons.Length == 0) return;

        selectedIndex += direction;

        if (selectedIndex >= buttons.Length) selectedIndex = 0;
        if (selectedIndex < 0) selectedIndex = buttons.Length - 1;

        EventSystem.current.SetSelectedGameObject(buttons[selectedIndex].gameObject);
    }

    private void ActivateButton()
    {
        if (buttons.Length == 0) return;

        buttons[selectedIndex].onClick.Invoke();
    }

    // ----------------- Limpieza de eventos -----------------
    private void WhenLoad()
    {
        // Desuscribir todos los eventos usando métodos nombrados
        InputManager.Actions.Mario.Pause.performed -= OnTogglePause;
        InputManager.Actions.UI.Pause.performed -= OnTogglePause;
        InputManager.Actions.UI.Cancel.performed -= OnTogglePause;

        InputManager.Actions.UI.PauseDown.performed -= OnPauseDown;
        InputManager.Actions.UI.PauseUp.performed -= OnPauseUp;
        InputManager.Actions.UI.Advance.performed -= OnAdvance;
    }
}