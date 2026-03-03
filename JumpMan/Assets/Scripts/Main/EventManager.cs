using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Clase que se encarga de gestionar los eventos del juego
/// </summary>
public class EventManager
{
    public UnityEvent managePoints = new UnityEvent();
    public UnityEvent manageVidas = new UnityEvent();
    public UnityEvent manageMonedas = new UnityEvent();
    public UnityEvent LoadingScene = new UnityEvent();
    public UnityEvent InicioVictoria = new UnityEvent();
    public UnityEvent StopDisplay = new UnityEvent();
    public UnityEvent StopPause = new UnityEvent();
    public UnityEvent cambioEstado = new UnityEvent();
    public UnityEvent changeIdioma = new UnityEvent();
}
