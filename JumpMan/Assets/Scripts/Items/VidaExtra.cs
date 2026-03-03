using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Clase del objeto 1UP que gestiona su movimiento y su interacción con Mario
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class VidaExtra : IMove
{
    /// <summary>
    /// si true, activa sus colisiones y permite ejecutar su lógica
    /// </summary>
    private bool _notInBloque = false;

    [SerializeField] private AudioClip _audioVidaExtra;

    void Start()
    {
        _rigidBody2D = GetComponent<Rigidbody2D>();
        _rigidBody2D.simulated = false;
        GetComponent<Collider2D>().enabled = false;
    }


    private void FixedUpdate()
    {
        if (_notInBloque == true)
        {
            Move();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Mario"))
        {
            Main.GameManager.PointDrop(transform, 0);
            AudioManager.PlayAudio(_audioVidaExtra);
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Permite al objeto interactuar con el entorno
    /// </summary>
    public void Activate()
    {
        _notInBloque = true;

        _rigidBody2D.simulated = true;
        _rigidBody2D.WakeUp(); //  CLAVE

        GetComponent<Collider2D>().enabled = true;

        StartCoroutine(WaitTodie());

    }

    IEnumerator WaitTodie()
    {
        yield return new WaitForSeconds(10);
        Destroy(gameObject);
    }

}
