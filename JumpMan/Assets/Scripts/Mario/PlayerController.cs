
using System.Collections;



using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Clase del objeto Mario que gestiona toda la lógica del jugador y la gestión de los hijos de este.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Stats Mario")]
    [SerializeField] private float _fuerzaSalto = 25f;
    [SerializeField] private float _acceleration = 0.3f;
    [SerializeField] private float _velocidadMaxima = 5f;
    private float _frenado;

    [Header("Rebote")]
    [SerializeField] float _fuerzaReboteMinima = 5f;
    [SerializeField] float _fuerzaReboteMaxima = 10f;
    private bool _rebotando = false;
    private float _fuerzaRebote = 0f;

    [Header("Fire")]
    [SerializeField] private GameObject _fireBall;
    [SerializeField] private float _velocidadLanzamiento = 10;
    [SerializeField] private float _MargenLanzamiento = 1;
    private int _bolasLanzadas = 0;

    [Header("Capas de Colision")]
    [SerializeField] private LayerMask _layerSuelo;


    [Header("Sonidos")]

    [SerializeField] AudioClip _cancionEstrella;
    [SerializeField] AudioClip _audioMuerte;
    [SerializeField] AudioClip _audioHit;
    [SerializeField] AudioClip _audioSalto;

    //Hijos
    private GameObject _manosMario;
    private GameObject _piesMario;

    //Variables varias
    private bool _crouched = false;
    private bool _inEstrella = false;
    private bool _deactivate = false;
    private int _contadorPuntos = 0;
    private Animator _marioAnimator;
    private Rigidbody2D _rigiMario;
    private Collider2D _colliderMario;
    private bool _invulnerable = false;

    [HideInInspector]public EstadosMario _estate = EstadosMario.child;


    private void Awake()
    {
        _rigiMario = GetComponent<Rigidbody2D>();
        _colliderMario = GetComponent<Collider2D>();
        InputManager.Actions.Mario.Jump.performed += JumpMario;
        InputManager.Actions.Mario.Fireball.performed += ThrowFireBall;
    }

    private void Start()
    {
        _manosMario = GetComponentInChildren<PunchController>().gameObject;
        _piesMario = GetComponentInChildren<FootController>().gameObject;
        if (_manosMario == null || _piesMario == null) { Debug.LogWarning("No Tiene Hijos"); return; }

        _marioAnimator = GetComponent<Animator>();
        _frenado = _acceleration;
        SetInitialState(Main.GameManager.MarioState);
    }

    private void Update()
    {
        ManageChilds();
    }

    /// <summary>
    /// -1- Comprueba si se está presionando el botón de agachar y se agacha en base a ello
    /// -2- Maneja el movimiento del jugador
    /// -3- Actualiza las animaciones
    /// -4- Actualiza algunas variables
    /// </summary>
    private void FixedUpdate()
    {
        if (!_deactivate)
        {
            if (InputManager.Actions.Mario.Crouch.IsPressed() && _estate != EstadosMario.child)
            {
                _crouched = true;
            }
            else
            {
                _crouched = false;
            }

            ManageMovement();

            UpdateAnimations();

            if (IsOnGround())
            {
                _rebotando = false;
            }

            if (IsOnGround() && !_inEstrella)
            {
                _contadorPuntos = 0;
            }
        }

    }


    #region MovimientoMario
    /// <summary>
    /// Maneja el movimiento del jugador
    /// </summary>
    private void ManageMovement()
    {
        ManageFall();

        if (!_crouched)
        {
            MoveMario();
        }
        else
        if (_crouched && !IsOnGround())
        {
            MoveMario();
        }
        else
        if (_crouched && IsOnGround())
        {

            FrenoMario();
        }
    }

    /// <summary>
    /// Maneja la caida
    /// </summary>
    private void ManageFall()
    {
        if (!InputManager.Actions.Mario.Jump.IsPressed() && _rigiMario.velocity.y >= 0 && !_rebotando)
        {
            _rigiMario.velocity = new Vector2(_rigiMario.velocity.x, 0f);
        }
    }

    /// <summary>
    /// Mueve al jugador lateralmente
    /// </summary>
    private void MoveMario()
    {
        Vector2 inputMov = InputManager.Actions.Mario.Move.ReadValue<Vector2>();
        bool isRunning = InputManager.Actions.Mario.Run.IsPressed();

        float acelerationForce = isRunning ? _acceleration * 2f : _acceleration;
        float velocityMax = isRunning ? _velocidadMaxima * 1.5f : _velocidadMaxima;

        _rigiMario.AddForce(inputMov * acelerationForce, ForceMode2D.Impulse);

        if (_rigiMario.velocity.x > velocityMax)
        {
            _rigiMario.velocity = new Vector2(velocityMax, _rigiMario.velocity.y);
        }
        else if (_rigiMario.velocity.x < -velocityMax)
        {
            _rigiMario.velocity = new Vector2(velocityMax * -1, _rigiMario.velocity.y);
        }

        FrenoMario();
    }

    /// <summary>
    /// Frena al jugador
    /// </summary>
    private void FrenoMario()
    {
        float freno = _frenado - 0.1f;
        if (InputManager.Actions.Mario.Move.ReadValue<Vector2>() == Vector2.zero || _crouched && IsOnGround())
        {
            if (_rigiMario.velocity.x < -freno)
            {
                _rigiMario.velocity = new Vector2(_rigiMario.velocity.x + _frenado, _rigiMario.velocity.y);
            }
            else if (_rigiMario.velocity.x > freno)
            {
                _rigiMario.velocity = new Vector2(_rigiMario.velocity.x - _frenado, _rigiMario.velocity.y);
            }
            else
            {
                _rigiMario.velocity = new Vector2(0f, _rigiMario.velocity.y);
            }
        }
    }

    /// <summary>
    /// Indica si el jugador se encuentra en el aire o no
    /// </summary>
    /// <returns> true, en el suelo; false, en el aire</returns>
    private bool IsOnGround()
    {
        //Lanzamos 3 Raycast
        var hit = Physics2D.Raycast(transform.position, Vector2.down, transform.localScale.y / 2 + 0.2f, _layerSuelo);

        var hit2 = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y),
            Vector2.down,
            transform.localScale.y / 2 + 0.2f, _layerSuelo);

        var hit3 = Physics2D.Raycast(new Vector2(transform.position.x + transform.localScale.x / 2, transform.position.y),
            Vector2.down,
            transform.localScale.y / 2 + 0.2f, _layerSuelo);

        //Determina si esta en el aire si ninguno de los raycast hacen contacto y no su velocidad en Y es distinta a 0
        if ((hit.collider != null || hit2.collider != null || hit3.collider != null) && Mathf.Abs(_rigiMario.velocity.y) < 0.01f)
        {

            return true;
        }
        else
        {

            return false;
        }
    }

    /// <summary>
    /// Ejecuta el salto del mario
    /// </summary>
    /// <param name="context"></param>
    private void JumpMario(InputAction.CallbackContext context)
    {
        if (IsOnGround() == true)
        {
            AudioManager.PlayAudio(_audioSalto);
            _rigiMario.velocity = new Vector2(_rigiMario.velocity.x, Vector2.up.y * _fuerzaSalto);
        }
    }

    /// <summary>
    /// Devuelve la variable IsOnground a elementos externos
    /// </summary>
    /// <returns></returns>

    public bool GetIsOnGround()
    {
        return IsOnGround();
    }
    #endregion

    #region ManejoEstados
    /// <summary>
    /// Actualiza el Estado de Mario
    /// </summary>
    public void UpdateState(EstadosMario state)
    {
        switch (state)
        {
            case EstadosMario.child:
                _marioAnimator.SetTrigger("ChangeToLittle");
                _marioAnimator.SetInteger("WhatStateIs", 0);
                Main.GameManager.ChangeState(state);
                break;

            case EstadosMario.Adult:
                _marioAnimator.SetTrigger("ChangeToAdult");
                _marioAnimator.SetInteger("WhatStateIs", 1);
                Main.GameManager.ChangeState(state);
                break;
            case EstadosMario.Fire:
                _marioAnimator.SetTrigger("ChangeToFlower");
                _marioAnimator.SetInteger("WhatStateIs", 2);
                Main.GameManager.ChangeState(state);
                StartCoroutine(GetFlowerAnimation());
                break;
        }
        _estate = state;
    }

    /// <summary>
    /// Establece el estado de mario al crearse el objeto
    /// </summary>
    public void SetInitialState(EstadosMario state)
    {
        switch (state)
        {
            case EstadosMario.child:
                _marioAnimator.SetInteger("WhatStateIs", 0);
                Main.GameManager.ChangeState(state);
                break;

            case EstadosMario.Adult:
                _marioAnimator.SetInteger("WhatStateIs", 1);
                Main.GameManager.ChangeState(state);
                break;
            case EstadosMario.Fire:
                _marioAnimator.SetInteger("WhatStateIs", 2);
                Main.GameManager.ChangeState(state);
                StartCoroutine(GetFlowerAnimation());
                break;
        }
        _estate = state;
    }

    /// <summary>
    /// Cambia de estado o muere
    /// </summary>
    public void Hitted()
    {
        if (!_inEstrella && !_invulnerable)
        {
            if (_estate == EstadosMario.child)
            {
                StartCoroutine(Die());
            }
            else
            {
                UpdateState(EstadosMario.child);
                StartCoroutine(Invencibilidad());
            }
            _invulnerable = true;
        }

    }

    /// <summary>
    /// Muere instantaneamente
    /// </summary>
    public void InstaKill()
    {
        UpdateState(EstadosMario.child);
        StartCoroutine(Die());
    }

    /// <summary>
    /// Se vuelve invencible por un breve periodo de tiempo
    /// </summary>
    IEnumerator Invencibilidad()
    {
        AudioManager.PlayAudio(_audioHit);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Mario"), LayerMask.NameToLayer("Enemies"), true);

        float duracion = 3f;
        float tiempo = 0f;

        int frameCount = 0;

        while (tiempo < duracion)
        {
            // esperar 1 frame
            yield return null;

            tiempo += Time.deltaTime;
            frameCount++;

            if (frameCount >= 5)
            {
                sr.enabled = !sr.enabled; // alternar visible / invisible
                frameCount = 0;
            }
        }

        // asegurar que quede visible al final
        sr.enabled = true;
        _invulnerable = false;
        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Mario"), LayerMask.NameToLayer("Enemies"), false);
    }


    /// <summary>
    /// Ejecuta la logica de morir 
    /// </summary>
    IEnumerator Die()
    {
        AudioManager.PlayAudio(_audioMuerte);

        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Mario"), LayerMask.NameToLayer("Enemies"), true);

        _marioAnimator.SetTrigger("Die");


        _rigiMario.velocity = new Vector2(0, 30);
        _colliderMario.enabled = false;
        _deactivate = true;
        yield return new WaitForSeconds(3);
        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Mario"), LayerMask.NameToLayer("Enemies"), false);
        Main.GameManager.ChangeVidas(-1);
        Main.levelManager.ChangeLevel();

    }


    /// <summary>
    /// Lanza bolas de fuego si esta en el estado fire
    /// </summary>
    void ThrowFireBall(InputAction.CallbackContext context)
    {
        if (_estate == EstadosMario.Fire && _bolasLanzadas < 3 && !_crouched)
        {
            _bolasLanzadas += 1;
            int dir = GetComponent<SpriteRenderer>().flipX ? -1 : 1;
            _marioAnimator.SetTrigger("Throw");
            GameObject fb = Instantiate(_fireBall, new Vector3(transform.position.x + _MargenLanzamiento * dir, transform.position.y, transform.position.z), Quaternion.identity);

            fb.GetComponent<FireBall>().Init(_velocidadLanzamiento, dir);

            StartCoroutine(RecuperarBola());
        }
    }

    /// <summary>
    /// Recupera bolas a lanzar conforme al tiempo
    /// </summary>
    /// <returns></returns>
    IEnumerator RecuperarBola()
    {
        yield return new WaitForSeconds(2f);
        _bolasLanzadas -= 1;


    }

    /// <summary>
    /// Cancela el estado de estrella conforme al tiempo
    /// </summary>
    /// <returns></returns>
    public IEnumerator Estrella()
    {
        _inEstrella = true;
        AudioClip cancionPausada = AudioManager.GetSong();
        AudioManager.PlaySong(_cancionEstrella);
        yield return new WaitForSeconds(15f);
        _inEstrella = false;
        AudioManager.PlaySong(cancionPausada);
        GetComponent<SpriteRenderer>().color = Color.white;
    }


    #endregion

    #region Animaciones
    /// <summary>
    /// Actualiza las animaciones de mario
    /// </summary>
    void UpdateAnimations()
    {
        SpriteRenderer sp = GetComponent<SpriteRenderer>();

        float freno = _frenado - 0.1f;
        if (!_crouched)
        {
            _marioAnimator.SetBool("IsCrouch", false);
            _marioAnimator.SetBool("OnAir", !IsOnGround());

            MovingAnim();

            ChangeDirAnim(sp, freno);
        }
        else
        {
            _marioAnimator.SetBool("IsCrouch", true);
        }

        if (_inEstrella && !_deactivate)
        {
            sp.color = Color.HSVToRGB(Mathf.PingPong(Time.time, 1), 1, 1);
        }
    }

    /// <summary>
    /// Establece la animacion de andar o estar quieto
    /// </summary>
    private void MovingAnim()
    {
        if (_rigiMario.velocity.x != 0)
        {
            _marioAnimator.SetBool("Moving", true);
        }
        else
        {
            _marioAnimator.SetBool("Moving", false);
        }
    }

    /// <summary>
    /// Establece la animacion de cambiar direccion
    /// </summary>
    private void ChangeDirAnim(SpriteRenderer sp, float freno)
    {
        if (_rigiMario.velocity.x > freno && IsOnGround())
        {
            if (_rigiMario.velocity.x > freno && IsOnGround() && InputManager.Actions.Mario.Move.ReadValue<Vector2>().x == -1)
            {
                _marioAnimator.SetTrigger("ChangeDir");
            }
            sp.flipX = false;
        }

        if (_rigiMario.velocity.x < -freno && IsOnGround())
        {
            if (_rigiMario.velocity.x < freno && IsOnGround() && InputManager.Actions.Mario.Move.ReadValue<Vector2>().x == 1)
            {
                _marioAnimator.SetTrigger("ChangeDir");
            }
            sp.flipX = true;
        }
    }

    /// <summary>
    /// Establece la animación de conseguir la flor
    /// </summary>
    IEnumerator GetFlowerAnimation()
    {

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        float duracion = .5f;
        float tiempo = 0f;

        int frameCount = 0;

        while (tiempo < duracion)
        {
            // esperar 1 frame
            yield return null;

            tiempo += Time.deltaTime;
            frameCount++;

            if (frameCount >= 5)
            {
                sr.enabled = !sr.enabled; // alternar visible / invisible
                frameCount = 0;
            }
        }

        // asegurar que quede visible al final
        sr.enabled = true;
    }


    /// <summary>
    /// Ejecuta la logica al ganar tocando la bandera
    /// </summary>
    public void WinBandera()
    {
        _rigiMario.gravityScale = 0.5f;
        InputManager.Actions.Mario.Jump.performed -= JumpMario;
        InputManager.Actions.Mario.Fireball.performed -= ThrowFireBall;
        _deactivate = true;
        _marioAnimator.SetTrigger("Win");
        _rigiMario.velocity = Vector2.zero;
    }

    /// <summary>
    /// Anima hacia la derecha al jugador tras ser llamado en la animacion del objeto Bandera
    /// </summary>
    public void QuitarAnimacionBandera()
    {
        _rigiMario.gravityScale = 1f;
        _marioAnimator.SetTrigger("Win");
        AnimacionDerecha();
    }

    /// <summary>
    /// Anima movimiento hacia la derecha al jugador
    /// </summary>

    public void AnimacionDerecha()
    {

        InputManager.Actions.Mario.Jump.performed -= JumpMario;
        InputManager.Actions.Mario.Fireball.performed -= ThrowFireBall;
        _deactivate = true;
        _rigiMario.velocity = new Vector2(1, 0);
    }

    /// <summary>
    /// Ejecuta la propiedades necesarias para la animación de bajada de la tuberia
    /// </summary>
    public void AnimacionTuberiaDown()
    {
        InputManager.Actions.Mario.Jump.performed -= JumpMario;
        InputManager.Actions.Mario.Fireball.performed -= ThrowFireBall;
        _deactivate = true;
        _rigiMario.gravityScale = 0;
    }

    #endregion

    /// <summary>
    /// Activa los hijos si esta en el aire
    /// </summary>
    private void ManageChilds()
    {
        if (IsOnGround())
        {
            _manosMario.GetComponent<Collider2D>().enabled = false;
            _piesMario.GetComponent<Collider2D>().enabled = false;
        }
        else
        {
            _manosMario.GetComponent<Collider2D>().enabled = true;
            _piesMario.GetComponent<Collider2D>().enabled = true;
        }
    }

    /// <summary>
    /// Ejecuta un impulso vertical hacia arriba al ser llamado
    /// </summary>
    public void Impulso()
    {
        ConteoRacha();
        if (!_rebotando)
        {
            _fuerzaRebote = _rigiMario.velocity.y;

        }
        if (_fuerzaRebote < _fuerzaReboteMinima && _fuerzaRebote >= 0)
        {
            _fuerzaRebote = 5;
        }
        _rebotando = true;


        if (_fuerzaRebote < 0)
        {
            _fuerzaRebote = _fuerzaRebote * -1;
        }
        if (_fuerzaRebote > _fuerzaReboteMaxima)
        {
            _fuerzaRebote = _fuerzaReboteMaxima;
        }
        _rigiMario.velocity = new Vector2(_rigiMario.velocity.x, 0);
        if (!InputManager.Actions.Mario.Jump.IsPressed())
        {
            _rigiMario.AddForce(Vector2.up * _fuerzaRebote, ForceMode2D.Impulse);
        }
        else
        {
            _rigiMario.AddForce(Vector2.up * _fuerzaRebote * 5 / 3, ForceMode2D.Impulse);
        }
    }

    /// <summary>
    /// Cambia las Estadísticas para poder llegar a la meta más facilmente
    /// </summary>
    public void ChangeStatsToWin()
    {
        _velocidadMaxima = _velocidadMaxima * 2;
    }

    /// <summary>
    /// Cuenta la racha de puntos hasta llegar a una vida extra
    /// </summary>
    public void ConteoRacha()
    {
        StopCoroutine(TiempoHastaCancelarRacha());
        int puntos = 0;

        switch (_contadorPuntos)
        {
            case 0: puntos = 100; break;
            case 1: puntos = 200; break;
            case 2: puntos = 400; break;
            case 3: puntos = 800; break;
            case 4: puntos = 1000; break;
            case 5: puntos = 2000; break;
            case 6: puntos = 4000; break;
            case 7: puntos = 8000; break;
            default: puntos = 0; break; // Aquí daremos 1UP si contadorPuntos >= 8
        }

        // Llamamos a PointDrop
        if (_contadorPuntos >= 8)
        {
            Main.GameManager.PointDrop(transform, 0); // Representa 1UP
            Main.GameManager.ChangeVidas(1);         // Sumar vida
        }
        else
        {
            Main.GameManager.PointDrop(transform, puntos);
        }

        _contadorPuntos++;
        StartCoroutine(TiempoHastaCancelarRacha());
    }

    /// <summary>
    /// Si se pasa el tiempo la racha se cancela
    /// </summary>
    IEnumerator TiempoHastaCancelarRacha()
    {
        yield return new WaitForSeconds(2f);
        _contadorPuntos = 0;
    }

    /// <summary>
    /// Gestiona las colisiones con el enemigo cuando se encuentra en el estado estrella
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy") && _inEstrella)
        {

            Destroy(collision.gameObject);
            ConteoRacha();
        }
    }

    /// <summary>
    /// Se desuscribe de los controles al ser destruido
    /// </summary>
    void OnDestroy()
    {
        InputManager.Actions.Mario.Jump.performed -= JumpMario;
        InputManager.Actions.Mario.Fireball.performed -= ThrowFireBall;
    }
}
