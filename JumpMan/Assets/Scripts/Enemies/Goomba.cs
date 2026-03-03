using System.Collections;
using UnityEngine;

/// <summary>
/// Clase del objeto goomba, gestiona su movimiento, y si checkHit es activada muere.
/// </summary>

public class Goomba : IMove, IsHitableAnimation
{
    Collider2D _colliderGoomba;

    bool die = false;
    void Start()
    {
        _rigidBody2D = GetComponent<Rigidbody2D>();
        _colliderGoomba = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Move();
    }

    public void CheckHit()
    {
        GetComponent<Animator>().SetTrigger("Die");
        PlayerController mario = FindAnyObjectByType<PlayerController>();
        if (mario.GetComponent<Collider2D>() != null) {

            _rigidBody2D.simulated = false;
            _colliderGoomba.enabled = false;
            mario.Impulso();

            StartCoroutine(WaitToDie());
        }
    }

    IEnumerator WaitToDie()
    {
        die = true;
        yield return new WaitForSeconds(.5f);
        Destroy(this.gameObject);
    }


    /// <summary>
    /// Modificación a CheckCollision de IMove que agrega le agrega al sistema de detección de Raycast la posibilidad de activar codigo en base a lo que colisiona el raycast
    /// </summary>
    protected override void CheckCollision()
    {
        
        float distanciaRaycast = 0.05f;

        Vector2 origen = new Vector2((_colliderGoomba.bounds.center.x + (0.01f + _colliderGoomba.bounds.extents.x) * _dirMov), _colliderGoomba.bounds.center.y);

        Vector2 direccion = new Vector2(_dirMov, 0);

        RaycastHit2D hit = Physics2D.Raycast(origen, direccion, distanciaRaycast, _collisionLayers);
        if (hit.collider != null)
        {
            Debug.Log("Golpeó a: " + hit.collider.name);


            if (hit.collider.CompareTag("Mario") && !die)
                hit.collider.GetComponent<PlayerController>().Hitted();
            else 
            {
                ChangeDirection();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Mario") && !die)
            collision.collider.GetComponent<PlayerController>().Hitted();
    }
}
