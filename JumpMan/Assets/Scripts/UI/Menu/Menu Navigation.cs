using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Permite navegar por el menu
/// </summary>
public class MenuNavigation : MonoBehaviour
{
    private Stack<GameObject> menuStack = new Stack<GameObject>();

    [SerializeField] private GameObject PrimerMenu;
    [SerializeField] private GameObject PrimeroSeleccionado;

    void Start()
    {
        OpenMenu(PrimerMenu, PrimeroSeleccionado);
    }

    public void OpenMenu(GameObject menu, GameObject primerBoton)
    {
        if (menuStack.Count > 0)
            menuStack.Peek().SetActive(false);

        menuStack.Push(menu);
        menu.SetActive(true);

        EventSystem.current.SetSelectedGameObject(primerBoton);
    }

    public void GoBack()
    {
        if (menuStack.Count <= 1)
            return;

        menuStack.Pop().SetActive(false);

        GameObject anterior = menuStack.Peek();
        anterior.SetActive(true);

        EventSystem.current.SetSelectedGameObject(
            anterior.GetComponent<MenuPanel>().seleccionPorDefecto
        );
    }
}
