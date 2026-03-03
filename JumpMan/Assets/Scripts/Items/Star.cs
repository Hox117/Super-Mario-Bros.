using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


/// <summary>
/// Clase del objeto Estrella que gestiona su movimiento y su interacción con Mario
/// </summary>
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class Star : MonoBehaviour
{
    Rigidbody2D _rigi;
    [SerializeField] float _velocity = 7;
    int _direction = 1;



    [SerializeField] float _bounceForce = 5f;
    SpriteRenderer _spriteRenderer;

    /// <summary>
    /// si true, activa sus colisiones y permite ejecutar su lógica
    /// </summary>
    private bool _notInBloque = false;

    private void Awake()
    {
        _rigi = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }
    //Establecemos las stats y eliminamos la posibilidad de colisionar mientras se ejecuta la animación de salida del bloque
    void Start()
    {
        _rigi.simulated = false;
        GetComponent<Collider2D>().enabled = false;

    }


    void Update()
    {
        //Si no se encuentra en el bloque, se mueve
        if (_notInBloque)
            _rigi.velocity = new Vector2(_velocity * _direction, _rigi.velocity.y);

        //animación cambio de color constante
        _spriteRenderer.color = Color.HSVToRGB(Mathf.PingPong(Time.time, 1), 1, 1);

    }

    /// <summary>
    /// Si choca contra algo que no es mario, rebota y si choca contra este le cambia de animación
    /// </summary>
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contactCount == 0)
            return;
        ContactPoint2D contact = collision.GetContact(0);

        BoteSuelo(contact);


        //Bote en pared
        if (Mathf.Abs(contact.normal.x) > 0.5f)
        {
            changeDirection();
        }


        if (collision.collider.CompareTag("Mario"))
        {
            if (collision.collider.GetComponent<PlayerController>() != null)
                collision.collider.GetComponent<PlayerController>().StartCoroutine("Estrella");

            Main.GameManager.PointDrop(transform, 1000);
            DestroySelf();
        }
    }

    /// <summary>
    /// Bota por el suelo con una probabilidad de cambiar de dirección
    /// </summary>
    /// <param name="contact"> Punto de contacto con el suelo, si es mayor de 0.5 bota</param>
    private void BoteSuelo(ContactPoint2D contact)
    {
        if (contact.normal.y > 0.5f)
        {
            if (Random.Range(0f, 1f) > 0.7f)
            {
                changeDirection();
            }
            _rigi.velocity = new Vector2(_rigi.velocity.x, _bounceForce);
        }
    }
    /// <summary>
    /// Permite al objeto interactuar con el entorno
    /// </summary>
    public void Activate()
    {
        _notInBloque = true;

        _rigi.simulated = true;
        _rigi.WakeUp(); //  CLAVE

        GetComponent<Collider2D>().enabled = true;
        StartCoroutine(WaitTodie());

    }

    void DestroySelf()
    {
        Destroy(gameObject);
    }

    public void changeDirection()
    {
        _direction *= -1;

    }

    /// <summary>
    /// Tiempo antes de autodestruirse por no haber sido tomada
    /// </summary>
    IEnumerator WaitTodie()
    {
        yield return new WaitForSeconds(10);
        DestroySelf();
    }


}
