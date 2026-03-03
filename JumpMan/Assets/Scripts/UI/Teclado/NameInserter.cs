using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Teclado virtual que registra la puntuación
/// </summary>
public class NameInserter : MonoBehaviour
{
    TextMeshProUGUI[] slots;
    int seleccion = 0;

    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private DisplayScoreTable scoreTable;
    [SerializeField] private GameObject PanelTeclado;
    [SerializeField] private GameObject PanelPuntuacion;

    [SerializeField] private GameObject SeleccionTrasEnter;

    [SerializeField] AudioClip _audioButton;

    /// <summary>
    /// Toma los huecos en los que se pueden insertar los textos
    /// </summary>
    private void Start()
    {
        slots = GetComponentsInChildren<TextMeshProUGUI>();
        UpdateSeleccion(seleccion);
    }

    /// <summary>
    /// En base al nombre del boton presionado se interactua de una forma u otra con el teclado
    /// </summary>
    public void OnButtonPressed()
    {
        GameObject selected = EventSystem.current.currentSelectedGameObject;

        if (selected == null) return;

        Debug.Log("Botón presionado: " + selected.name);

        AudioManager.PlayAudio(_audioButton);
        switch (selected.name)
        {
            case "Espacio":
                CambiarLetra(" ");
                SeleccionarDerecha();
                break;
            case "Left":
                SeleccionarIzquierda();
                break;
            case "Enter":
                Insert();
                break;
            case "Right":
                SeleccionarDerecha();
                break;
            case "Retroceso":
                CambiarLetra("_");
                SeleccionarIzquierda();
                break;
            default:
                CambiarLetra(selected.name);
                SeleccionarDerecha();
                break;
        }
    }
    /// <summary>
    /// Se inserta la puntuación en la lista junto con el nombre creado y se desactiva
    /// </summary>
    private void Insert()
    {
        scoreManager.AddScore(GetName(), Main.GameManager.PuntosTotales, Main.GameManager.TiempoTotal);
        PanelTeclado.SetActive(false);
        for (int i = 0; i < slots.Length; i++)
        {
            Image img = slots[i].transform.parent.GetComponent<Image>();
            if (img != null)
                img.color = Color.green;
        }
        EventSystem.current.SetSelectedGameObject(SeleccionTrasEnter);
        PanelPuntuacion.SetActive(true);
        scoreTable.RefreshTable();
    }

    /// <summary>
    /// Indica cual slot es seleccionado
    /// </summary>
    private void UpdateSeleccion(int numSeleccion)
    {
        if (slots == null || slots.Length == 0) return;


        for (int i = 0; i < slots.Length; i++)
        {
            Image img = slots[i].transform.parent.GetComponent<Image>();
            if (img != null)
                img.color = Color.white;
        }

        seleccion = Mathf.Clamp(numSeleccion, 0, slots.Length - 1);

        Image selectedImg = slots[seleccion].transform.parent.GetComponent<Image>();

        if (selectedImg != null)
            selectedImg.color = Color.yellow;
    }

    /// <summary>
    /// Cambia el string del slot
    /// </summary>
    private void CambiarLetra(string letra)
    {
        slots[seleccion].text = letra;
    }

    /// <summary>
    /// Selecciona el slot de la derecha
    /// </summary>
    private void SeleccionarDerecha()
    {
        if (seleccion < slots.Length-1)
        UpdateSeleccion(seleccion+1);
    }

    /// <summary>
    /// Selecciona el slot de la izquierda
    /// </summary>
    private void SeleccionarIzquierda()
    {
        if (seleccion > 0)
        UpdateSeleccion(seleccion-1);
    }

    /// <summary>
    /// Obtiene el nombre generado por los slots
    /// </summary>
    private string GetName()
    {
        foreach (var slot in slots)
        {
            if (slot.text == "_")
            {
                slot.text = " ";
            }
        }
        string name = (slots[0].text + slots[1].text + slots[2].text);
        if (name == "   ") name = "ABC";
        return name;
    }
}
