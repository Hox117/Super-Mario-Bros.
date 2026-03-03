using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.Image;

/// <summary>
/// Clase Base que define el movimiento de un elemento
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class IMove : MonoBehaviour
{
    protected Rigidbody2D _rigidBody2D;

    [SerializeField] protected float _velocity = 1;

    [SerializeField] protected int _dirMov = -1;

    [SerializeField] protected LayerMask _collisionLayers;

    protected void Move()
    {
        _rigidBody2D.velocity = new Vector2(
                        _velocity * _dirMov,
                        _rigidBody2D.velocity.y
                    );

        CheckCollision();
    }

    /// <summary>
    /// Comprueba la colision lateral con el entorno mediante un raycast
    /// </summary>
    protected virtual void CheckCollision()
    {
        Collider2D collider = GetComponent<Collider2D>();
        float distanciaRaycast = 0.05f;
        
        Vector2 origen = new Vector2((collider.bounds.center.x + (0.01f + collider.bounds.extents.x)*_dirMov), collider.bounds.center.y);

        Vector2 direccion = new Vector2(_dirMov,0);

        RaycastHit2D hit = Physics2D.Raycast(origen, direccion, distanciaRaycast, _collisionLayers);
        if (hit.collider != null)
        {
            Debug.Log("Golpeó a: " + hit.collider.name);
            ChangeDirection();
        }

        Debug.DrawRay(origen, direccion * distanciaRaycast, Color.red);
    }

    public void ChangeDirection()
    {
        _dirMov *= -1;

    }
}
