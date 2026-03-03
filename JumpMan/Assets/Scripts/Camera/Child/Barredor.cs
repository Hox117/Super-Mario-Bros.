using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// clase que se encarga de borrar los elementos que ya no están visibles en la cámara
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Barredor : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Escenario"))
        {
            Destroy(collision.gameObject);
        }
    }
}
