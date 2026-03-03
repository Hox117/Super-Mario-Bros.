using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Clase del objeto KoopaVerde, gestiona su movimiento, y sus estaodos al ser golpeado.
/// </summary>
public class KoopaBase : IMove, IsHitableAnimation
{
    protected enum Koopa_state
    {
        Walk, Caparazon, Pateado
    }



    protected Koopa_state _estate = Koopa_state.Walk;
    protected float _velocityEstate0 = 0;

    private Collider2D _colliderKoopa;

    [SerializeField] protected AudioClip _audioBoteCaparazon;
    [SerializeField] protected AudioClip _audioPateo;

    /// <summary>
    /// Multiplicador de Velocidad aplicado cuando se patea
    /// </summary>
    [SerializeField] protected int _MultiplicadorPateo = 6;
    void Start()
    {
        _rigidBody2D = GetComponent<Rigidbody2D>();
        _velocityEstate0 = _velocity;
        _colliderKoopa = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        switch (_estate)
        {
            case Koopa_state.Walk:
                _velocity = _velocityEstate0;
                Move();
                break;
            case Koopa_state.Pateado:
                _velocity = _velocityEstate0 * _MultiplicadorPateo;
                Move();
                break;
        }
        GetComponent<SpriteRenderer>().flipX = _dirMov > 0;
    }

    public void CheckHit()
    {
        StopAllCoroutines();

        GetComponent<Animator>().SetTrigger("Hit");
        PlayerController mario = FindObjectOfType<PlayerController>();
        Collider2D collider = mario.GetComponent<Collider2D>();

        switch (_estate)
        {
            case Koopa_state.Walk:
                mario.Impulso();
                StartCoroutine(WaitToRevive());
                _estate = Koopa_state.Caparazon;
                break;
            case Koopa_state.Caparazon:
                Pateo(collider);
                break;
            case Koopa_state.Pateado:
                mario.Impulso();
                _rigidBody2D.velocity = Vector2.zero;
                _estate = Koopa_state.Caparazon;
                break;
        }

        StartCoroutine(IgnorarTemporalmenteMario(collider));
    }

    /// <summary>
    /// Necesario cuando Mario colisiona desde la parte contraria al Raycast
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Collider2D collider = collision.collider;
        switch (_estate)
        {
            case Koopa_state.Walk:
                if (collider.CompareTag("Mario"))
                {
                    collider.GetComponent<PlayerController>().Hitted();
                }
                break;
            case Koopa_state.Caparazon:
                if (collider.CompareTag("Mario"))
                {
                    Pateo(collider);
                }
                break;
            case Koopa_state.Pateado:
                if (collider.CompareTag("Mario"))
                {
                    collider.GetComponent<PlayerController>().Hitted();
                }
                break;
        }
    }

    /// <summary>
    /// Cambia de estado al Koopa y ejecuta el pateo
    /// </summary>
    /// <param name="collider"> collider del objeto que patea</param>
    private void Pateo(Collider2D collider)
    {
        StopAllCoroutines();
        Transform transformMario = collider.transform;
        GetComponent<Animator>().SetTrigger("Pateado");

        _dirMov = DireccionPateo(transformMario) ? 1 : -1;
        if (CalcularPuedeBote(transformMario)) transformMario.GetComponent<PlayerController>().Impulso();
        _estate = Koopa_state.Pateado;

        StartCoroutine(IgnorarTemporalmenteMario(collider));

        AudioManager.PlayAudio(_audioPateo);
    }

    /// <summary>
    /// Determina la dirección del pateo en base a la posición en X del objeto que patea
    /// </summary>
    /// <param name="transformMario"> transform del objeto que patea</param>
    /// <returns></returns>
    private bool DireccionPateo(Transform transformMario)
    {
        return transformMario.position.x < transform.position.x;

    }

    /// <summary>
    /// Calcula si puede botar por encima de el, en caso de que lo patee demasiado alejado al centro, no puede
    /// </summary>
    /// <param name="transformMario"> transform del objeto que va a botar</param>
    /// <returns></returns>
    private bool CalcularPuedeBote(Transform transformMario)
    {
        return Mathf.Abs(transformMario.position.x - transform.position.x) <= 0.5f;

    }


    /// <summary>
    /// Espera unos segundos y después cambia al estado Walk
    /// </summary>
    /// <returns></returns>
    IEnumerator WaitToRevive()
    {
        yield return new WaitForSeconds(5f);
        GetComponent<Animator>().SetTrigger("Revive");
        _estate = Koopa_state.Walk;
    }

    /// <summary>
    /// Se espera unos segundos para procesar el siguiente golpeo
    /// waiting = true, no puede volver a ser golpeado
    /// waiting = false, puede ser golpeado
    /// </summary>
    /// <returns></returns>
    IEnumerator IgnorarTemporalmenteMario(Collider2D marioCollider)
    {
        Physics2D.IgnoreCollision(_colliderKoopa, marioCollider, true);
        yield return new WaitForSeconds(0.3f);
        Physics2D.IgnoreCollision(_colliderKoopa, marioCollider, false);
    }

    /// <summary>
    /// Modificación a CheckCollision de IMove que agrega le agrega al sistema de detección de Raycast la posibilidad de activar codigo en base a lo que colisiona el raycast
    /// </summary>
    protected override void CheckCollision()
    {
        Collider2D collider = GetComponent<Collider2D>();
        float distanciaRaycast = 0.05f;

        Vector2 origen = new Vector2((collider.bounds.center.x + (0.01f + collider.bounds.extents.x) * _dirMov), collider.bounds.center.y);

        Vector2 direccion = new Vector2(_dirMov, 0);

        RaycastHit2D hit = Physics2D.Raycast(origen, direccion, distanciaRaycast, _collisionLayers);
        if (hit.collider != null)
        {
            Debug.Log("Golpeó a: " + hit.collider.name);
            switch (_estate)
            {
                case Koopa_state.Walk:
                    if (!hit.collider.CompareTag("Mario"))
                        ChangeDirection();
                    break;

                case Koopa_state.Pateado:
                    if (hit.collider.CompareTag("Enemy"))
                    {
                        Destroy(hit.collider.gameObject);
                        Main.GameManager.PointDrop(transform, 500);
                    }
                    else
                    if (!hit.collider.CompareTag("Mario"))
                    {
                        ChangeDirection();
                        AudioManager.PlayAudio(_audioBoteCaparazon);
                    }
                    break;
            }

        }

        Debug.DrawRay(origen, direccion * distanciaRaycast, Color.red);
    }

}
