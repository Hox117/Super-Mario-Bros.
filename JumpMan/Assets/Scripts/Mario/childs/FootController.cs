using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Clase que define el comportamiento cuando los pies de Mario colisionan con un objeto del entorno
/// </summary>
public class FootController : MonoBehaviour
{
    PlayerController _player;

    [SerializeField] AudioClip _audioBote;
    private void Start()
    {
        
        _player = transform.parent.GetComponent<PlayerController>();
        if (_player == null) return;
    }

    /// <summary>
    /// Si Mario cae sobre algo, comprueba si ha caido sobre un enemigo y si es asi, activa la reacción al ser golpeado del enemigo.
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.GetComponent<IsHitableAnimation>() != null && collider.CompareTag("Enemy"))
        {
            if (_player.GetComponent<Rigidbody2D>().velocity.y < 0)
            {
                collider.GetComponent<IsHitableAnimation>().CheckHit();
                AudioManager.PlayAudio(_audioBote);
            }
        }
    }
}
