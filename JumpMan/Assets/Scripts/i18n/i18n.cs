using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Clase que gestiona el idioma del juego
/// </summary>
public class i18n
{
    private Dictionary<string, string> translationsDictionary = new Dictionary<string, string>();


    public i18n()
    {
        ChangeLanguage();
    }


    /// <summary>
    /// Crea un diccionario usando los objetos TranslateItem como referencia
    /// </summary>
    /// <param name="translations"> Objetos a Traducir creados en json</param>
    /// <returns></returns>
    private Dictionary<string, string> ConvertToDictionary(List<TranslateItem> translations)
    {
        Dictionary<string, string> result = new Dictionary<string, string>();
        foreach (var translation in translations)
        {
            if (!result.TryAdd(translation.key, translation.valor))
            {
                Debug.Log("Error traduciendo: " + translation);
            }
        }
        return result;
    }

    /// <summary>
    /// Obtiene el texto en base al key insertado
    /// </summary>
    public string Get(string key)
    {
        if (!this.translationsDictionary.TryGetValue(key, out string valor))
            return "Error";

        return valor;
    }

    /// <summary>
    /// Cambia el diccionario de traducciones
    /// </summary>
    public void ChangeLanguage()
    {
        string language = Main.configuration.idioma.ToString();
        TextAsset contentJson = Resources.Load<TextAsset>($"18n/{language}");

        TranslationsDTO translationsDTO = JsonUtility.FromJson<TranslationsDTO>(contentJson.text);

        translationsDictionary = ConvertToDictionary(translationsDTO.translations);

        Main.eventManager.changeIdioma.Invoke();
    }


}
