using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Clase que se encarga de cargar las escenas de forma asíncrona
/// </summary>
public class LoadScene : MonoBehaviour
{

    [SerializeField] float duracion = 1f;
    void Start()
    {
        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator LoadSceneAsync()
    {
        string sceneToLoad = Main.levelManager.Nivel.ToString();
        Debug.Log("Cargando escena: " + sceneToLoad);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneToLoad);
        asyncLoad.allowSceneActivation = false;

        while (asyncLoad.progress < 0.9f)
        {
            Debug.Log(asyncLoad.progress);
            yield return null;
        }

        Debug.Log("Escena lista, esperando transición...");

        yield return new WaitForSeconds(duracion); // Pantalla tipo Mario

        asyncLoad.allowSceneActivation = true;
    }
}
