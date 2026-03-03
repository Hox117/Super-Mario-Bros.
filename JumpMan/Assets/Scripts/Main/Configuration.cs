using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Clase que se encarga de gestionar la configuracion del juego
/// </summary>
public class Configuration 
{
    public Idioma idioma { get; private set; } = Idioma.Espanol;

    public Dificultad dificultad { get; private set; } = Dificultad.Normal;
  

    public void CambiarIdioma(Idioma idioma)
    {
        this.idioma = idioma;
        Main.i18n.ChangeLanguage();
    }

    /// <summary>
    /// Cambia la dificultad
    /// </summary>
    public void ChangeDificultad(Dificultad dificultad)
    {
        this.dificultad = dificultad;
        if (this.dificultad == Dificultad.Facil)
        {
            ChangeVidas(5);
        }
        else if (this.dificultad == Dificultad.Normal)
        {
            ChangeVidas(3);
        }
        else
        {
            ChangeVidas(0);
        }
    }

    /// <summary>
    /// cambia las vidas especificadas en la dificultad
    /// </summary>
    private void ChangeVidas(int vidasDestino)
    {
        Main.GameManager.ChangeVidas((vidasDestino-Main.GameManager.Vidas));
    }
}
