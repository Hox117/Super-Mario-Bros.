using System.Collections;
using UnityEngine;

/// <summary>
/// Clase Base del Bloque que incluye el movimiento, la logica de las físicas y la creación de monedas.
/// </summary>
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class BlockBase : MonoBehaviour, IsHitableAnimation
{
    [Header("Bloque")]
    ///<summary> 
    ///Offset del eje Y en el que se mueve el bloque.
    ///</summary>
    [SerializeField] private float _offsetYBloque = 0.5f;

    /// <summary> 
    /// Velocidad de la animación del Bloque.
    /// </summary>
    [SerializeField] private float _velocidadBloque = 5;

    /// <summary>
    /// true, deja de poder ser golpeado; false, puede ser golpeado.
    /// </summary>
    protected bool _isActivated = false;
    protected bool _inAnimation = false;


    [Header("Coin")]
    ///<summary> 
    ///Prefab Moneda.
    ///</summary>
    [SerializeField] protected Coin _Coin;

    /// <summary> 
    /// Numero de monedas a soltar.
    /// </summary>
    [SerializeField] protected int _NumberCoinsToDrop;

    /// <summary> Indica si salen todas las monedas a la vez.</summary>
    [SerializeField] protected bool _exitAtTheSameTime = false;

    protected bool _coinsDropped = false;
    private int _coinDropCounter = 0;


    [Header("Drop")]

    /// <summary>
    /// Velocidad a la que salen los items, incluyendose las monedas.
    /// </summary>
    [SerializeField] protected float _velocityItemInside = 5;

    /// <summary> 
    /// Offset del eje Y hasta el que llega la animacion antes de ser soltados.
    /// </summary>
    [SerializeField] protected float _offsetItemInside = 1.5f;


    protected GameObject _mario;


    protected virtual void Start()
    {
        _mario = FindAnyObjectByType<PlayerController>().gameObject;
        if (_mario == null)
        {
            Debug.LogWarning("No se ha encontrado a Mario");
            return;
        }
        if (_Coin != null)
            _Coin.drop = true;
    }


    public virtual void CheckHit()
    {
        if (!_isActivated)
        {
            EjecutarAnim();

            InstanciarMonedas();
        }
    }

    private void EjecutarAnim()
    {
        StartCoroutine(hitAnim(transform, transform.position, _velocidadBloque, _offsetYBloque, true));
    }

    /// <summary>
    /// Animación que primero alza el bloque y luego lo baja, indicando que ya ha sido golpeado
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="ubicacionInicial"></param>
    /// <param name="velocidad"></param>
    /// <param name="offsetY"></param>
    /// <param name="retrocede"> true, vuelve a ubicaciónInicial; false, se queda en offsetY</param>

    protected virtual IEnumerator hitAnim(Transform transform, Vector3 ubicacionInicial, float velocidad, float offsetY, bool retrocede)
    {
        _inAnimation = true;
        _isActivated = true;

        Vector3 posicionObjetivo = ubicacionInicial + Vector3.up * offsetY;

        do
        {
            MoveTowards(transform, posicionObjetivo, velocidad);
            yield return null;
        } while (transform.position != posicionObjetivo);

        posicionObjetivo = ubicacionInicial;

        if (retrocede)
        {
            do
            {
                MoveTowards(transform, posicionObjetivo, velocidad);
                yield return null;
            } while (transform.position != posicionObjetivo);
        }

        posicionObjetivo = transform.position + Vector3.up * offsetY; ;
        _inAnimation = false;
    }


    protected virtual void MoveTowards(Transform transform, Vector3 posicionObjetivo, float Velocidad)
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            posicionObjetivo,
            Velocidad * Time.deltaTime);
    }



    protected void InstanciarMonedas()
    {
        if (!PuedeInstanciarMonedas())
            return;
        StartCoroutine(CoinCreator(_Coin, _exitAtTheSameTime));
    }

    private bool PuedeInstanciarMonedas()
    {
        return !_coinsDropped
            && _Coin != null
            && _NumberCoinsToDrop > 0
            && _velocityItemInside > 0
            && _offsetItemInside != 0;
    }


    /// <summary>
    /// Instancia las Monedas.
    /// </summary>
    /// <param name="coin"> Prefab Moneda.</param>
    /// <param name="exitAtTheSameTime"> true, salen de forma seguida; false, sale solo una.</param>
    /// <returns></returns>
    private IEnumerator CoinCreator(Coin coin, bool exitAtTheSameTime)
    {
        if (exitAtTheSameTime == true)
        {
            yield return SpawnAllCoins();
        }
        else
        {
            yield return SpawnSingleCoin();
        }

        if (_coinDropCounter >= _NumberCoinsToDrop)
        {
            _coinsDropped = true;
        }
    }

    private IEnumerator SpawnAllCoins()
    {
        for (int i = 0; i < _NumberCoinsToDrop; i++)
        {
            yield return CrearYAnimarMoneda();
            _coinDropCounter++;
        }
    }
    private IEnumerator SpawnSingleCoin()
    {
        if (_coinDropCounter >= _NumberCoinsToDrop)
            yield break;

        yield return CrearYAnimarMoneda();
        _coinDropCounter++;
    }
    private IEnumerator CrearYAnimarMoneda()
    {
        
        Coin coinItem = GenerateCoin();

        yield return StartCoroutine(
            hitAnim(
            coinItem.transform,
            coinItem.transform.position,
            _velocityItemInside * 2,
            _offsetItemInside * 2,
            false
            )
        );

        coinItem.Activate();
    }

    private Coin GenerateCoin()
    {
        Coin coinItem = Instantiate(
                             _Coin,
                             new Vector3(
                                 transform.position.x,
                                 transform.position.y,
                                 transform.position.z + 0.1f
                                 ),
                             transform.rotation
                         );

        return coinItem;
    }


    /// <summary>
    /// Lógica que decide que hacer al colisionar con un objeto mientras se halla en plena animación.
    /// </summary>
    protected void OnCollisionStay2D(Collision2D collision)
    {
        if (_inAnimation && collision.collider.GetComponent<IMove>() != null)
        {
            collision.collider.GetComponent<IMove>().ChangeDirection();
        }

        if (_inAnimation && collision.collider.GetComponent<IsHitableAnimation>() != null)
        {
            collision.collider.GetComponent<IsHitableAnimation>().CheckHit();
        }
    }

    ///<summary> Llamado desde otras clases devuelve si el objeto ya ha sido activado</summary>
    public bool GetActivated()
    {
        return _isActivated;
    }
}
