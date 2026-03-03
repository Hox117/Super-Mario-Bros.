using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Clase que gestiona los cambios de escena, niveles y zonas del juego
/// </summary>
public class LevelManager
{
    public NombreCheckpoint checkpoint { get; private set; }

    /// <summary>
    /// NombreNiveles puede ser una Zona, nivel completamente nuevo o escena.
    /// Las escenas no siguen la nomenclatura de los niveles y zonas.
    /// Las zonas se muestran con un ºX.
    /// </summary>
    public NombreNiveles Nivel { get; private set; }

    /// <summary>
    /// Cambia el checkpoint registrado
    /// </summary>
    public void ChangeCheckpoint(NombreCheckpoint nombreCheckpoint)
    {
        checkpoint = nombreCheckpoint;
    }

    /// <summary>
    /// Cambia de escena a otro nivel si no se indica nada se repite la escena
    /// </summary>
    
    public void ChangeLevel(NombreNiveles nombreNiveles)
    {
        Debug.Log("Cambiando De Nivel");
        Nivel = nombreNiveles;
        Main.eventManager.StopDisplay.Invoke();
        Main.GameManager.contador = 0;
        SceneManager.LoadScene(NombreNiveles.ToAnotherLevel.ToString());
    }
    /// <summary>
    /// Cambia de escena a otro nivel si no se indica nada se repite la escena
    /// </summary>

    public void ChangeLevel()
    {
        Debug.Log("Repitiendo Escena");
        Main.eventManager.StopDisplay.Invoke();
        if (Main.GameManager.Vidas < 0)
        {
            Main.eventManager.LoadingScene.Invoke();
            SceneManager.LoadScene(NombreNiveles.FinalScreen.ToString());
        }
        else
        {
            Main.GameManager.contador = 0;
            SceneManager.LoadScene(NombreNiveles.ToAnotherLevel.ToString());
        }
    }

    /// <summary>
    /// Cambia de escena a otra zona si no se indica nada se repite la escena
    /// </summary>

    public void ChangeZone(NombreNiveles nombreZona)
    {
        Debug.Log("Cambiando De Zona");
        Main.eventManager.StopDisplay.Invoke();
        Nivel = nombreZona;
        SceneManager.LoadScene(NombreNiveles.ToAnotherZone.ToString());
    }
}
