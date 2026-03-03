using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Clase del objeto KoopaRojo hija de Koopa Base, agrega un sistema detección del suelo
/// </summary>
public class KoopaRojo : KoopaBase, IsHitableAnimation
{
    [SerializeField] LayerMask _groundMask;
    void Update()
    {
        if (_estate == Koopa_state.Walk) { 
            CheckFloor();
        }
    }

    /// <summary>
    /// Comprueba si se encuentra suelo por delante suya
    /// </summary>
    void CheckFloor()
    {
        float distance = 2f; // distancia del raycast
        Vector2 direccion = Vector2.zero;
        if (_dirMov < 0)
        {
            direccion = new Vector2(-1, -1).normalized;
        }
        if (_dirMov > 0)
        {
            direccion = new Vector2(1,-1).normalized;
        }
         // 45° hacia abajo

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direccion, distance, _groundMask);

        if (hit.collider == null)
        {
            ChangeDirection();
        }

        // Debug para visualizar el rayo
        Debug.DrawRay(transform.position, direccion * distance, Color.red);
    }

}
