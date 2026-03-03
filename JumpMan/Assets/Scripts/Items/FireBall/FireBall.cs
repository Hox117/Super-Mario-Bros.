using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]

/// <summary>
/// Clase del objeto goomba, gestiona su movimiento, y si checkHit es activada muere.
/// </summary>
public class FireBall : MonoBehaviour
{
    Rigidbody2D _rigi;
    float _velocity;
    int _direction;

    int _contBotes = 0;

    bool _destroy = false;

    [SerializeField] float _bounceForce = 5f;

    [SerializeField] AudioClip _audioThrow;

    [SerializeField] AudioClip _audioExplosion;

    /// <summary>
    /// llamada desde PlayerController, sirve para establecer las variables cuando es generada
    /// </summary>
    /// <param name="vel"> velocidad de movimiento</param>
    /// <param name="dir"> direccion del movimiento</param>
    public void Init(float vel, int dir)
    {
        _velocity = vel; _direction = dir; 
    }
    void Start()
    {
        _rigi = GetComponent<Rigidbody2D>();
        AudioManager.PlayAudio(_audioThrow);
    }

   
    void Update()
    {
        Move();
    }

    private void Move()
    {
        if (!_destroy)
            _rigi.velocity = new Vector2(_velocity * _direction, _rigi.velocity.y);
    }

    /// <summary>
    /// Gestiona el conteo de botes y las colisiones, interactuando con el entorno en base a ciertas opciones
    /// </summary>
    void OnCollisionEnter2D(Collision2D collision)
    {
        ContactPoint2D puntoContacto = collision.GetContact(0);
        _contBotes++;

        //Ejecuta el bote al chocar contra el suelo
        if (puntoContacto.normal.y > 0.5f)
        {
            _rigi.velocity = new Vector2(_rigi.velocity.x, _bounceForce);
        }

        //Se elimina si ha chocado contra la pared
        if (Mathf.Abs(puntoContacto.normal.x) > 0.5f)
        {
            SetDestroyAnimation();
        }

        //si choca contra un enemigo lo mata y se destruye
        if (CollisionIsEnemy(collision))
        {
            Destroy(collision.collider.gameObject);
            Main.GameManager.PointDrop(transform, 200);
            SetDestroyAnimation();
        }

        //si la cantidad de botes es mayor a 3 se destruye
        if (_contBotes >= 3)
        {
            SetDestroyAnimation();
        }
    }

    private static bool CollisionIsEnemy(Collision2D collision)
    {
        return collision.collider.GetComponent<IsHitableAnimation>() != null 
            && collision.collider.CompareTag("Enemy");
    }

    void SetDestroyAnimation()
    {
        AudioManager.PlayAudio(_audioExplosion);
        GetComponent<Animator>().SetTrigger("Explode");
        _destroy = true;
        _rigi.velocity = Vector2.zero;
        _rigi.isKinematic = true;
        
        GetComponent<Collider2D>().enabled = false;
    }

}
