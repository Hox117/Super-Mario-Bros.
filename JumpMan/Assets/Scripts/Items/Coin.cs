using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Clase del objeto Moneda y sus derivados
/// </summary>

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Coin : MonoBehaviour
{

    private Rigidbody2D _rigidBody2D;
    [SerializeField] AudioClip _sonido;

    /// <summary>
    /// true, la moneda es soltada por un bloque; 
    /// false, la moneda se encuentra en el entorno;
    /// </summary>
    public bool drop = false;
   

    

    private void Start()
    {
        _rigidBody2D = GetComponent<Rigidbody2D>();

        if (drop)
        {
            AudioManager.PlayAudio(_sonido);
            _rigidBody2D.simulated = false;
            GetComponent<Collider2D>().enabled = false;
        } else
        {
            _rigidBody2D.isKinematic = true;
        }
       
        
    }
   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Mario"))
        {
            Activate();
        }
    }

    /// <summary>
    /// Aplica su puntuación y registra el conteo de la moneda, después se destruye el objeto.
    /// </summary>
    public void Activate()
    {
        if (!drop) AudioManager.PlayAudio(_sonido);
        Main.GameManager.AddCoin();
        Main.GameManager.PointDrop(transform, 200);
        Destroy(this.gameObject);
    }

}
