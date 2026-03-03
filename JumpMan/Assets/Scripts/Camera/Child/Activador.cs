using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Clase que se encarga de activar los objetos activables antes de que se muestren en cámara
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Activador : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        var objectToActive = collision.GetComponent<IActivable>();
        if (objectToActive!=null)
        {
            
            Debug.Log("hola");
            objectToActive.Activate();
        }
    }
}
