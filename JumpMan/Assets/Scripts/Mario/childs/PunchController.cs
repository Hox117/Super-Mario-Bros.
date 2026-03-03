using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controla el impacto de los puños de Mario contra bloques
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class PunchController : MonoBehaviour
{
    private PlayerController _player;
    private bool _alreadyHit;

    private List<Collider2D> _candidatos = new();

    private Rigidbody2D _rigiMario;
    private Collider2D _colliderPuno;

    private void Start()
    {
        _player = transform.parent.GetComponent<PlayerController>();
        _rigiMario = _player.GetComponent<Rigidbody2D>();
        _colliderPuno = GetComponent<Collider2D>();
    }

    private void FixedUpdate()
    {
        if (_player.GetIsOnGround())
        {
            _alreadyHit = false;
        }
        if (_alreadyHit) return;

        if (_rigiMario.velocity.y > 0 && _candidatos.Count > 0)
        {
            CheckCercano();
        }
    }

    /// <summary>
    /// Comprueba si el collider que ha entrado es un bloque y si lo es, lo agrega a una lista de posibles bloques que romper
    /// </summary>
    /// <param name="collider"></param>
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (!collider.CompareTag("Enemy") &&
            collider.GetComponent<IsHitableAnimation>() != null)
        {
            BlockBase bloque = collider.GetComponent<BlockBase>();
            if (bloque != null && !bloque.GetActivated())
            {
                if (!_candidatos.Contains(collider))
                    _candidatos.Add(collider);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (_candidatos.Contains(collider))
        {
            _candidatos.Remove(collider);
        }
    }

    /// <summary>
    /// Comprueba el objeto golpeado más cercano al puño
    /// </summary>
    private void CheckCercano()
    {
        if (_candidatos.Count == 0) return;

        Collider2D closest = null;
        float minDistance = float.MaxValue;

        Vector2 myCenter = _colliderPuno.bounds.center;

        foreach (var candidato in _candidatos)
        {
            if (candidato == null) continue;

            float distance = Mathf.Abs(
                candidato.bounds.center.x - myCenter.x
            );

            if (distance < minDistance)
            {
                minDistance = distance;
                closest = candidato;
            }
        }

        if (closest != null)
        {
            closest.GetComponent<IsHitableAnimation>()?.CheckHit();
            _alreadyHit = true;
        }

        _candidatos.Clear();
    }
}