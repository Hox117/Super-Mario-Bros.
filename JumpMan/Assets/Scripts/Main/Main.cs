using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Raiz de los objetos estaticos del juego
/// </summary>
public static partial class Main
{
    public static GameManager GameManager;
    public static i18n i18n;
    public static EventManager eventManager;
    public static LevelManager levelManager;
    public static Configuration configuration;
    

    

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Start()
    {
        Debug.Log("Main inicializado");
        GameManager = new GameManager();
        eventManager = new EventManager();
        levelManager = new LevelManager();
        configuration = new Configuration();
        i18n = new i18n();
    }

}
