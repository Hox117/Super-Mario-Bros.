using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Clase del objeto powerUp
/// -1- gestiona cual generarse cuando son creados por un Question Block
/// -2- Activa su lógica
/// </summary>

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class PowerUp : IMove
{
    private enum PowerUpState
    {
        isMushroom, isFlower
    }


    [SerializeField] private PowerUpState _powerUpState = PowerUpState.isMushroom;

    /// <summary>
    /// si true, activa sus colisiones y permite ejecutar su lógica
    /// </summary>
    private bool _notInBloque = false;

    /// <summary>
    /// true, suelto en el suelo;
    /// false, va a ser soltado por un bloque
    /// </summary>
    [SerializeField] private bool _isDropped = false;

    [SerializeField] private AudioClip _audioGiveState;

    /// <summary>
    /// Se Establece que objeto es y su lógica, en base al estado de mario
    /// </summary>
    private void Start()
    {
        _rigidBody2D = GetComponent<Rigidbody2D>();
        Animator animator = GetComponent<Animator>();

        if (Main.GameManager.MarioState != EstadosMario.child)
        {
            _powerUpState = PowerUpState.isFlower;
            animator.SetTrigger("IsFlower");
        }
        else
        {
            _powerUpState = PowerUpState.isMushroom;
            animator.SetTrigger("IsMushroom");
        }

        CheckIsDropped(animator);
    }

    /// <summary>
    /// Comprueba si el objeto se encuentra suelto en el suelo o si va a ser soltado por un bloque.
    /// En caso de estar en el suelo, se activa
    /// </summary>
    private void CheckIsDropped(Animator animator)
    {
        if (!_isDropped)
        {
            _rigidBody2D.simulated = false;
            GetComponent<Collider2D>().enabled = false;
        }
        else
        {
            _notInBloque = true;
        }
    }

    private void FixedUpdate()
    {
        if (_powerUpState == PowerUpState.isMushroom && _notInBloque)
        {
            Move();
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


    }

    /// <summary>
    /// Establece la lógica al chocar con Mario
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Collider2D collider = collision.collider;
        EstadosMario state = EstadosMario.Adult;
        if (collider.CompareTag("Mario"))
        {
            switch (_powerUpState)
            {
                case PowerUpState.isMushroom:
                    state = EstadosMario.Adult;
                    Main.GameManager.PointDrop(transform, 1000);
                    Destroy(this.gameObject);
                    break;
                case PowerUpState.isFlower:
                    state = EstadosMario.Fire;
                    Main.GameManager.PointDrop(transform, 1000);
                    Destroy(this.gameObject);
                    break;
            }
            if (collider.GetComponent<PlayerController>() != null)
            {
                collider.GetComponent<PlayerController>().UpdateState(state);
            }
            AudioManager.PlayAudio(_audioGiveState);
        }


    }


}
