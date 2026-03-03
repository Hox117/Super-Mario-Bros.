using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Actualiza el texto al idioma de la configuracion
/// </summary>
public class ManageText : MonoBehaviour
{
    private TextMeshProUGUI _textUGUI;
    private TextMeshPro _textTMPro;
    [SerializeField] private string _key;
    private bool _selectedUGUI = false;

    private void Awake()
    {
        SearchText();
    }


    private void SearchText()
    {
        if (!TryGetComponent<TextMeshProUGUI>(out _) &&
            !TryGetComponent<TextMeshPro>(out _))
        {
            Debug.LogError("Este componente requiere un TextMeshProUGUI o un TextMeshPro.", this);
        }
        else
        {
            _textTMPro = GetComponent<TextMeshPro>();
            _textUGUI = GetComponent<TextMeshProUGUI>();
            if (_textTMPro != null)
            {
                _selectedUGUI = false;
            }
            if (_textUGUI != null)
            {
                _selectedUGUI = true;
            }
        }
    }

    private void Start()
    {
        SearchText();
        ActualizarTexto();
        Main.eventManager.changeIdioma.AddListener(ActualizarTexto);
    }

    private void ActualizarTexto()
    {
        if (_key != null)
        {
            if (!_selectedUGUI)
            {
                this._textTMPro.text = Main.i18n.Get(_key);
            }
            else
            {
                this._textUGUI.text = Main.i18n.Get(_key);
            }
        }
    }
}
